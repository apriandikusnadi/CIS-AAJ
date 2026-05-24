using CIS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CIS.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserTaskController : Controller
    {
        private readonly appContext _context;

        public UserTaskController(appContext context)
        {
            _context = context;
        }

        [HttpGet("Index")]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("GetList")]
        public async Task<IActionResult> GetList()
        {
            if (!TryGetCurrentUserId(out var currentUserId))
                return Unauthorized(new { success = false, message = "User login tidak valid" });

            var tasks = await (from task in _context.UserTasks
                               join submitted in _context.Users on task.SubmittedId equals submitted.Id into submittedJoin
                               from submitted in submittedJoin.DefaultIfEmpty()
                               join so in _context.Soheaders on task.TaskNo equals so.SoNo into soJoin
                               from so in soJoin.DefaultIfEmpty()
                               where task.UserId == currentUserId
                               orderby task.TaskDate descending
                               select new
                               {
                                   taskId = task.Id,
                                   task.TaskDate,
                                   task.TaskNo,
                                   task.SubmittedId,
                                   submittedBy = submitted != null
                                       ? (string.IsNullOrWhiteSpace(submitted.DisplayName) ? submitted.UserName : submitted.DisplayName)
                                       : string.Empty,
                                   requestId = task.TaskType == "SO_Export" && so != null ? (Guid?)so.Id : null,
                                   soApvCode = so != null ? so.ApvCode : null
                               }).ToListAsync();

            var requestIds = tasks
                .Where(x => x.requestId.HasValue)
                .Select(x => x.requestId!.Value)
                .Distinct()
                .ToList();

            var apvHistories = requestIds.Count == 0
                ? new List<ApvHistory>()
                : await _context.ApvHistories
                    .Where(x => x.RequestId.HasValue && requestIds.Contains(x.RequestId.Value))
                    .OrderByDescending(x => x.Sequence)
                    .ThenByDescending(x => x.ApvDate)
                    .ToListAsync();

            var data = tasks.Select(task =>
            {
                var history = task.requestId.HasValue
                    ? apvHistories.FirstOrDefault(x => x.RequestId == task.requestId && x.UserId == task.SubmittedId)
                        ?? apvHistories.FirstOrDefault(x => x.RequestId == task.requestId)
                    : null;

                return new
                {
                    taskId = task.taskId,
                    taskDate = task.TaskDate,
                    taskNo = task.TaskNo,
                    submittedBy = task.submittedBy,
                    submittedStatus = history?.ApvStatus ?? task.soApvCode ?? "S",
                    statusComment = history?.Comment
                };
            });

            return Ok(data);
        }

        [HttpGet("GetDetail/{taskId:guid}")]
        public async Task<IActionResult> GetDetail(Guid taskId)
        {
            if (!TryGetCurrentUserId(out var currentUserId))
                return Unauthorized(new { success = false, message = "User login tidak valid" });

            var task = await _context.UserTasks.FirstOrDefaultAsync(x => x.Id == taskId && x.UserId == currentUserId);
            if (task == null)
                return NotFound(new { success = false, message = "Task tidak ditemukan" });

            var submittedBy = await _context.Users
                .Where(x => x.Id == task.SubmittedId)
                .Select(x => string.IsNullOrWhiteSpace(x.DisplayName) ? x.UserName : x.DisplayName)
                .FirstOrDefaultAsync();

            if (task.TaskType == "SO_Export")
            {
                var salesOrder = await _context.Soheaders
                    .Where(x => x.SoNo == task.TaskNo && x.IsDelete != true)
                    .Select(x => new
                    {
                        soId = x.Id,
                        soDate = x.SoDate,
                        soNo = x.SoNo,
                        contNo = x.ContNo,
                        buyerId = x.BuyerId,
                        buyerName = _context.Buyers.Where(b => b.Id == x.BuyerId).Select(b => b.BuyerName).FirstOrDefault(),
                        revNo = x.RevNo,
                        apvCode = x.ApvCode
                    })
                    .FirstOrDefaultAsync();

                if (salesOrder == null)
                    return NotFound(new { success = false, message = "Sales Order tidak ditemukan" });

                var latestStatusNote = await _context.ApvHistories
                    .Where(x => x.RequestId == salesOrder.soId
                        && (x.ApvStatus == "R" || x.ApvStatus == "C")
                        && !string.IsNullOrWhiteSpace(x.Comment))
                    .OrderByDescending(x => x.Sequence)
                    .ThenByDescending(x => x.ApvDate)
                    .Select(x => new
                    {
                        statusCode = x.ApvStatus,
                        note = x.Comment
                    })
                    .FirstOrDefaultAsync();

                var details = await (from dt in _context.Sodetails
                                     join prd in _context.Products on dt.ProductId equals prd.Id into productJoin
                                     from prd in productJoin.DefaultIfEmpty()
                                     where dt.SoHdId == salesOrder.soId
                                     select new
                                     {
                                         soDtId = dt.Id,
                                         productId = dt.ProductId,
                                         productCode = prd != null ? prd.ProductCode : string.Empty,
                                         productName = prd != null ? prd.ProductName : string.Empty,
                                         quantity = dt.Quantity,
                                         packing = dt.Packing,
                                         stuffing = dt.StuffingDate,
                                         destination = dt.Destination,
                                         specialCondition = dt.SpcConditon,
                                         note = dt.Note
                                     }).ToListAsync();

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        taskId = task.Id,
                        taskType = task.TaskType,
                        taskDate = task.TaskDate,
                        submittedBy,
                        soId = salesOrder.soId,
                        soDate = salesOrder.soDate,
                        soNo = salesOrder.soNo,
                        contNo = salesOrder.contNo,
                        buyerId = salesOrder.buyerId,
                        buyerName = salesOrder.buyerName,
                        revNo = salesOrder.revNo,
                        apvCode = salesOrder.apvCode,
                        isRevisionTask = salesOrder.apvCode == "R",
                        latestStatusCode = latestStatusNote != null ? latestStatusNote.statusCode : null,
                        latestStatusNote = latestStatusNote != null ? latestStatusNote.note : null,
                        details
                    }
                });
            }

            return BadRequest(new { success = false, message = $"TaskType {task.TaskType} belum didukung" });
        }

        [HttpGet("GetApprovalHistory/{taskId:guid}")]
        public async Task<IActionResult> GetApprovalHistory(Guid taskId)
        {
            if (!TryGetCurrentUserId(out var currentUserId))
                return Unauthorized(new { success = false, message = "User login tidak valid" });

            var task = await _context.UserTasks.FirstOrDefaultAsync(x => x.Id == taskId && x.UserId == currentUserId);
            if (task == null)
                return NotFound(new { success = false, message = "Task tidak ditemukan" });

            var taskContext = await BuildTaskContextAsync(task);
            if (taskContext == null)
                return BadRequest(new { success = false, message = "Data request task tidak ditemukan" });

            var data = await (from apv in _context.ApvHistories
                              join usr in _context.Users on apv.UserId equals usr.Id into userJoin
                              from usr in userJoin.DefaultIfEmpty()
                              join flowHd in _context.FlowHeaders on apv.FlowHdId equals flowHd.Id into flowHeaderJoin
                              from flowHd in flowHeaderJoin.DefaultIfEmpty()
                              join apvPos in _context.ApvPositions on flowHd.ApvPositionId equals apvPos.Id into apvPositionJoin
                              from apvPos in apvPositionJoin.DefaultIfEmpty()
                              where apv.RequestId == taskContext.RequestId
                              orderby apv.Sequence ascending, apv.ApvDate ascending
                              select new
                              {
                                  status = apv.ApvStatus,
                                  submittedBy = usr != null ? (string.IsNullOrWhiteSpace(usr.DisplayName) ? usr.UserName : usr.DisplayName) : string.Empty,
                                  positionApv = apv.FlowHdId == null ? "Originator" : (apvPos != null ? apvPos.PosName : string.Empty),
                                  submittedDate = apv.ApvDate,
                                  information = apv.Comment,
                                  sequence = apv.Sequence
                              }).ToListAsync();

            return Ok(data);
        }

        [HttpGet("GetJsonTaskCount")]
        [HttpGet("~/api/task/GetJsonTaskCount")]
        public async Task<IActionResult> GetJsonTaskCount()
        {
            if (!TryGetCurrentUserId(out var currentUserId))
                return Ok(new { count = 0 });

            var count = await _context.UserTasks.CountAsync(x => x.UserId == currentUserId);
            return Ok(new { count });
        }

        [HttpPost("Approve")]
        public async Task<IActionResult> Approve([FromBody] TaskActionRequest request)
        {
            if (!TryGetCurrentUserId(out var currentUserId))
                return Unauthorized(new { success = false, message = "User login tidak valid" });

            var task = await _context.UserTasks.FirstOrDefaultAsync(x => x.Id == request.TaskId && x.UserId == currentUserId);
            if (task == null)
                return NotFound(new { success = false, message = "Task tidak ditemukan" });

            var taskContext = await BuildTaskContextAsync(task);
            if (taskContext == null)
                return BadRequest(new { success = false, message = "Data request task tidak ditemukan" });

            var now = DateTime.Now;
            var loginName = User.FindFirstValue(ClaimTypes.Name) ?? "System";
            var currentSequence = await GetNextSequenceAsync(taskContext.RequestId);
            var nextFlowHeader = await GetNextFlowHeaderAsync(task.TaskType, currentSequence + 1);
            var nextApprover = nextFlowHeader == null ? null : await GetFlowApproverAsync(nextFlowHeader.Id);

            var comment = nextApprover == null
                ? "Process All Approval Completed"
                : $"Form has been sent and waiting approval from '{nextApprover.DisplayName}'";

            await using var trx = await _context.Database.BeginTransactionAsync();

            try
            {
                _context.ApvHistories.Add(new ApvHistory
                {
                    Id = Guid.NewGuid(),
                    RequestId = taskContext.RequestId,
                    UserId = currentUserId,
                    FlowHdId = await GetUserFlowHeaderIdAsync(currentUserId, task.TaskType),
                    ApvStatus = "A",
                    ApvDate = now,
                    Sequence = currentSequence,
                    Comment = comment
                });

                _context.UserTasks.Remove(task);

                if (taskContext.SalesOrder != null)
                {
                    taskContext.SalesOrder.ApvCode = nextApprover == null ? "A" : "S";
                    taskContext.SalesOrder.FlowId = nextFlowHeader?.Id;
                    taskContext.SalesOrder.ModifiedBy = loginName;
                    taskContext.SalesOrder.ModifiedDate = now;
                }

                if (nextApprover != null)
                {
                    _context.UserTasks.Add(new UserTask
                    {
                        Id = Guid.NewGuid(),
                        TaskDate = now,
                        TaskNo = task.TaskNo,
                        SubmittedId = currentUserId,
                        UserId = nextApprover.UserId,
                        TaskType = task.TaskType
                    });
                }

                await _context.SaveChangesAsync();
                await trx.CommitAsync();

                return Ok(new { success = true, message = nextApprover == null ? "Task approved dan approval selesai" : "Task approved" });
            }
            catch
            {
                await trx.RollbackAsync();
                throw;
            }
        }

        [HttpPost("Revise")]
        public async Task<IActionResult> Revise([FromBody] TaskActionRequest request)
        {
            if (!TryGetCurrentUserId(out var currentUserId))
                return Unauthorized(new { success = false, message = "User login tidak valid" });

            if (string.IsNullOrWhiteSpace(request.Note))
                return BadRequest(new { success = false, message = "Note revisi wajib diisi" });

            var task = await _context.UserTasks.FirstOrDefaultAsync(x => x.Id == request.TaskId && x.UserId == currentUserId);
            if (task == null)
                return NotFound(new { success = false, message = "Task tidak ditemukan" });

            var taskContext = await BuildTaskContextAsync(task);
            if (taskContext == null)
                return BadRequest(new { success = false, message = "Data request task tidak ditemukan" });

            var now = DateTime.Now;
            var loginName = User.FindFirstValue(ClaimTypes.Name) ?? "System";
            var currentSequence = await GetNextSequenceAsync(taskContext.RequestId);
            var originatorId = await _context.ApvHistories
                .Where(x => x.RequestId == taskContext.RequestId && x.Sequence == 0 && x.UserId.HasValue)
                .Select(x => x.UserId)
                .FirstOrDefaultAsync() ?? task.SubmittedId;

            await using var trx = await _context.Database.BeginTransactionAsync();

            try
            {
                if (originatorId.HasValue)
                {
                    _context.UserTasks.Add(new UserTask
                    {
                        Id = Guid.NewGuid(),
                        TaskDate = now,
                        TaskNo = task.TaskNo,
                        SubmittedId = currentUserId,
                        UserId = originatorId,
                        TaskType = task.TaskType
                    });
                }

                _context.ApvHistories.Add(new ApvHistory
                {
                    Id = Guid.NewGuid(),
                    RequestId = taskContext.RequestId,
                    UserId = currentUserId,
                    FlowHdId = await GetUserFlowHeaderIdAsync(currentUserId, task.TaskType),
                    ApvStatus = "R",
                    ApvDate = now,
                    Sequence = currentSequence,
                    Comment = request.Note
                });

                _context.UserTasks.Remove(task);

                if (taskContext.SalesOrder != null)
                {
                    taskContext.SalesOrder.ApvCode = "R";
                    taskContext.SalesOrder.FlowId = null;
                    taskContext.SalesOrder.ModifiedBy = loginName;
                    taskContext.SalesOrder.ModifiedDate = now;
                }

                await _context.SaveChangesAsync();
                await trx.CommitAsync();

                return Ok(new { success = true, message = "Task berhasil direvisi" });
            }
            catch
            {
                await trx.RollbackAsync();
                throw;
            }
        }

        [HttpPost("Reject")]
        public async Task<IActionResult> Reject([FromBody] TaskActionRequest request)
        {
            if (!TryGetCurrentUserId(out var currentUserId))
                return Unauthorized(new { success = false, message = "User login tidak valid" });

            if (string.IsNullOrWhiteSpace(request.Note))
                return BadRequest(new { success = false, message = "Note reject wajib diisi" });

            var task = await _context.UserTasks.FirstOrDefaultAsync(x => x.Id == request.TaskId && x.UserId == currentUserId);
            if (task == null)
                return NotFound(new { success = false, message = "Task tidak ditemukan" });

            var taskContext = await BuildTaskContextAsync(task);
            if (taskContext == null)
                return BadRequest(new { success = false, message = "Data request task tidak ditemukan" });

            var now = DateTime.Now;
            var loginName = User.FindFirstValue(ClaimTypes.Name) ?? "System";
            var currentSequence = await GetNextSequenceAsync(taskContext.RequestId);

            await using var trx = await _context.Database.BeginTransactionAsync();

            try
            {
                _context.ApvHistories.Add(new ApvHistory
                {
                    Id = Guid.NewGuid(),
                    RequestId = taskContext.RequestId,
                    UserId = currentUserId,
                    FlowHdId = await GetUserFlowHeaderIdAsync(currentUserId, task.TaskType),
                    ApvStatus = "C",
                    ApvDate = now,
                    Sequence = currentSequence,
                    Comment = request.Note
                });

                _context.UserTasks.Remove(task);

                if (taskContext.SalesOrder != null)
                {
                    taskContext.SalesOrder.ApvCode = "C";
                    taskContext.SalesOrder.ModifiedBy = loginName;
                    taskContext.SalesOrder.ModifiedDate = now;
                }

                await _context.SaveChangesAsync();
                await trx.CommitAsync();

                return Ok(new { success = true, message = "Task berhasil direject" });
            }
            catch
            {
                await trx.RollbackAsync();
                throw;
            }
        }

        private bool TryGetCurrentUserId(out Guid userId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userIdClaim, out userId);
        }

        private async Task<int> GetNextSequenceAsync(Guid requestId)
        {
            return (await _context.ApvHistories
                .Where(x => x.RequestId == requestId)
                .MaxAsync(x => (int?)x.Sequence) ?? -1) + 1;
        }

        private async Task<Guid?> GetUserFlowHeaderIdAsync(Guid userId, string? taskType)
        {
            return await (from fd in _context.FlowDetails
                          join fh in _context.FlowHeaders on fd.FlowHdId equals fh.Id
                          join fn in _context.FlowNames on fh.FlowNameId equals fn.Id
                          where fd.UserId == userId && fn.FlowName1 == taskType
                          orderby fh.Urutan
                          select fd.FlowHdId)
                .FirstOrDefaultAsync();
        }

        private async Task<FlowHeader?> GetNextFlowHeaderAsync(string? taskType, int urutan)
        {
            if (string.IsNullOrWhiteSpace(taskType))
                return null;

            var flowNameId = await _context.FlowNames
                .Where(x => x.FlowName1 == taskType)
                .Select(x => (Guid?)x.Id)
                .FirstOrDefaultAsync();

            if (!flowNameId.HasValue)
                return null;

            return await _context.FlowHeaders
                .Where(x => x.FlowNameId == flowNameId && x.Urutan == urutan)
                .OrderBy(x => x.Urutan)
                .FirstOrDefaultAsync();
        }

        private async Task<ApproverResult?> GetFlowApproverAsync(Guid flowHeaderId)
        {
            return await (from fd in _context.FlowDetails
                          join usr in _context.Users on fd.UserId equals usr.Id
                          where fd.FlowHdId == flowHeaderId && usr.IsDelete != true
                          orderby usr.DisplayName, usr.UserName
                          select new ApproverResult
                          {
                              UserId = usr.Id,
                              DisplayName = string.IsNullOrWhiteSpace(usr.DisplayName) ? (usr.UserName ?? usr.Id.ToString()) : usr.DisplayName
                          })
                .FirstOrDefaultAsync();
        }

        private async Task<TaskRequestContext?> BuildTaskContextAsync(UserTask task)
        {
            if (task.TaskType == "SO_Export")
            {
                var salesOrder = await _context.Soheaders.FirstOrDefaultAsync(x => x.SoNo == task.TaskNo && x.IsDelete != true);
                if (salesOrder == null)
                    return null;

                return new TaskRequestContext
                {
                    RequestId = salesOrder.Id,
                    SalesOrder = salesOrder
                };
            }

            return null;
        }

        private sealed class TaskRequestContext
        {
            public Guid RequestId { get; set; }

            public Soheader? SalesOrder { get; set; }
        }

        private sealed class ApproverResult
        {
            public Guid UserId { get; set; }

            public string DisplayName { get; set; } = string.Empty;
        }

        public sealed class TaskActionRequest
        {
            public Guid TaskId { get; set; }

            public string? Note { get; set; }
        }
    }
}
