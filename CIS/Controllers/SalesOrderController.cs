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
    public class SalesOrderController : Controller
    {
        private readonly appContext _context;

        public SalesOrderController(appContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        [HttpGet("Index")]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("GetList")]
        public async Task<IActionResult> GetList(DateTime? startDate, DateTime? endDate)
        {
            var effectiveEndDate = (endDate ?? DateTime.Today).Date;
            var effectiveStartDate = (startDate ?? effectiveEndDate.AddYears(-1)).Date;
            var exclusiveEndDate = effectiveEndDate.AddDays(1);

            var data = await (from so in _context.Soheaders
                              join buyer in _context.Buyers on so.BuyerId equals buyer.Id into buyerJoin
                              from buyer in buyerJoin.DefaultIfEmpty()
                              where so.IsDelete != true
                                    && so.SoDate.HasValue
                                    && so.SoDate.Value >= effectiveStartDate
                                    && so.SoDate.Value < exclusiveEndDate
                              orderby so.CreatedDate descending
                              select new
                              {
                                  soId = so.Id,
                                  soDate = so.SoDate,
                                  soNo = so.SoNo,
                                  contNo = so.ContNo,
                                  revNo = so.RevNo,
                                  apvCode = so.ApvCode,
                                  buyerName = buyer != null ? buyer.BuyerName : string.Empty,
                                  createdBy = so.CreatedBy,
                                  createdDate = so.CreatedDate,
                                  modifiedBy = so.ModifiedBy,
                                  modifiedDate = so.ModifiedDate
                              }).ToListAsync();

            return Ok(data);
        }

        [HttpGet("GetApprovalHistory/{soId}")]
        public async Task<IActionResult> GetApprovalHistory(Guid soId)
        {
            var data = await (from apv in _context.ApvHistories
                              join usr in _context.Users on apv.UserId equals usr.Id into userJoin
                              from usr in userJoin.DefaultIfEmpty()
                              join flowHd in _context.FlowHeaders on apv.FlowHdId equals flowHd.Id into flowHeaderJoin
                              from flowHd in flowHeaderJoin.DefaultIfEmpty()
                              join apvPos in _context.ApvPositions on flowHd.ApvPositionId equals apvPos.Id into apvPositionJoin
                              from apvPos in apvPositionJoin.DefaultIfEmpty()
                              where apv.RequestId == soId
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

        [HttpGet("GetBuyers")]
        public async Task<IActionResult> GetBuyers()
        {
            var buyers = await _context.Buyers
                .Where(x => x.IsDelete != true)
                .OrderBy(x => x.BuyerName)
                .Select(x => new
                {
                    buyerId = x.Id,
                    buyerName = x.BuyerName
                })
                .ToListAsync();

            return Ok(buyers);
        }

        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _context.Products
                .Where(x => x.IsDelete != true)
                .OrderBy(x => x.ProductCode)
                .Select(x => new
                {
                    productId = x.Id,
                    productCode = x.ProductCode,
                    productName = x.ProductName
                })
                .ToListAsync();

            return Ok(products);
        }

        [HttpGet("GetProductParameters/{productId}")]
        public async Task<IActionResult> GetProductParameters(Guid productId)
        {
            try
            {
                var data = await _context.ProductParameters
                    .Where(x => x.ProductId == productId)
                    .Include(x => x.Param)
                    .Include(x => x.Method)
                    .Include(x => x.Unit)
                    .Include(x => x.Spec)
                    .Select(x => new
                    {
                        paramName = x.Param != null ? x.Param.Parameter : string.Empty,
                        methodName = x.Method != null ? x.Method.Method : string.Empty,
                        unitName = x.Unit != null ? x.Unit.Unit : string.Empty,
                        specName = x.Spec != null ? x.Spec.SpecName : string.Empty
                    })
                    .ToListAsync();

                return Ok(data);
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error in GetProductParameters: {ex.Message}");
                return StatusCode(500, new { success = false, message = "Error loading product parameters", error = ex.Message });
            }
        }

        [HttpGet("Get/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var header = await _context.Soheaders
                .Where(x => x.Id == id && x.IsDelete != true)
                .Select(x => new
                {
                    soId = x.Id,
                    soDate = x.SoDate,
                    soNo = x.SoNo,
                    contNo = x.ContNo,
                    buyerId = x.BuyerId,
                    revNo = x.RevNo,
                    apvCode = x.ApvCode
                })
                .FirstOrDefaultAsync();

            if (header == null)
            {
                return NotFound(new { success = false, message = "Sales Order not found" });
            }

            var details = await (from dt in _context.Sodetails
                                 join prd in _context.Products on dt.ProductId equals prd.Id into productJoin
                                 from prd in productJoin.DefaultIfEmpty()
                                 where dt.SoHdId == id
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

            var detailResult = details.Select(x => new
            {
                soDtId = x.soDtId,
                productId = x.productId,
                productCode = x.productCode,
                productName = x.productName,
                quantity = x.quantity,
                packing = x.packing,
                stuffing = x.stuffing,
                destination = x.destination,
                specialCondition = x.specialCondition,
                note = x.note
            });

            return Ok(new
            {
                success = true,
                data = new
                {
                    header.soId,
                    header.soDate,
                    header.soNo,
                    header.contNo,
                    header.buyerId,
                    header.revNo,
                    header.apvCode,
                    details = detailResult
                }
            });
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] SaveSoRequest request)
        {
            if (!request.SoDate.HasValue)
                return BadRequest(new { success = false, message = "SO Date is required" });

            if (string.IsNullOrWhiteSpace(request.SoNumber))
                return BadRequest(new { success = false, message = "SO Number is required" });

            if (string.IsNullOrWhiteSpace(request.ContractNumber))
                return BadRequest(new { success = false, message = "Contract Number is required" });

            if (!request.BuyerId.HasValue)
                return BadRequest(new { success = false, message = "Buyer is required" });

            var loginName = User.FindFirstValue(ClaimTypes.Name) ?? "System";
            var now = DateTime.Now;

            await using var trx = await _context.Database.BeginTransactionAsync();

            try
            {
                Soheader header;
                string? originalSoNo = request.SoNumber;

                if (request.SoId.HasValue)
                {
                    header = await _context.Soheaders.FirstOrDefaultAsync(x => x.Id == request.SoId.Value && x.IsDelete != true);
                    if (header == null)
                        return NotFound(new { success = false, message = "Sales Order not found" });

                    originalSoNo = header.SoNo;
                    header.SoNo = request.SoNumber;
                    header.ContNo = request.ContractNumber;
                    header.SoDate = request.SoDate;
                    header.BuyerId = request.BuyerId;
                    header.RevNo = request.RevNo;
                    header.ApvCode = string.IsNullOrWhiteSpace(header.ApvCode) ? "D" : header.ApvCode;
                    header.ModifiedBy = loginName;
                    header.ModifiedDate = now;
                }
                else
                {
                    header = new Soheader
                    {
                        Id = Guid.NewGuid(),
                        SoNo = request.SoNumber,
                        ContNo = request.ContractNumber,
                        SoDate = request.SoDate,
                        BuyerId = request.BuyerId,
                        RevNo = request.RevNo,
                        ApvCode = "D",
                        IsDelete = false,
                        CreatedBy = loginName,
                        CreatedDate = now
                    };

                    _context.Soheaders.Add(header);
                }

                var incomingDetails = request.Details ?? new List<SaveSoDetailRequest>();

                foreach (var item in incomingDetails)
                {
                    if (!item.SoDtId.HasValue)
                    {
                        if (item.IsDeleted || !item.ProductId.HasValue)
                            continue;

                        _context.Sodetails.Add(new Sodetail
                        {
                            Id = Guid.NewGuid(),
                            SoHdId = header.Id,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            Packing = item.Packing,
                            StuffingDate = item.Stuffing,
                            Destination = item.Destination,
                            SpcConditon = item.SpecialCondition,
                            Note = item.Note
                        });

                        continue;
                    }

                    var detail = await _context.Sodetails.FirstOrDefaultAsync(x => x.Id == item.SoDtId.Value && x.SoHdId == header.Id);
                    if (detail == null)
                        continue;

                    if (item.IsDeleted)
                    {
                        var productCode = await _context.Products
                            .Where(x => x.Id == detail.ProductId)
                            .Select(x => x.ProductCode)
                            .FirstOrDefaultAsync();

                        var revisions = await _context.SoRevHistories
                            .Where(x => x.SoNo == header.SoNo && x.ProductCode == productCode)
                            .ToListAsync();

                        if (revisions.Count > 0)
                        {
                            _context.SoRevHistories.RemoveRange(revisions);
                        }

                        _context.Sodetails.Remove(detail);
                        continue;
                    }

                    detail.ProductId = item.ProductId;
                    detail.Quantity = item.Quantity;
                    detail.Packing = item.Packing;
                    detail.StuffingDate = item.Stuffing;
                    detail.Destination = item.Destination;
                    detail.SpcConditon = item.SpecialCondition;
                    detail.Note = item.Note;
                }

                await _context.SaveChangesAsync();
                await trx.CommitAsync();

                var details = await (from dt in _context.Sodetails
                                     join prd in _context.Products on dt.ProductId equals prd.Id into productJoin
                                     from prd in productJoin.DefaultIfEmpty()
                                     where dt.SoHdId == header.Id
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

                var responseDetail = details.Select(x => new
                {
                    x.soDtId,
                    x.productId,
                    x.productCode,
                    x.productName,
                    x.quantity,
                    x.packing,
                    x.stuffing,
                    destination = x.destination,
                    specialCondition = x.specialCondition,
                    note = x.note
                });

                return Ok(new
                {
                    success = true,
                    message = "Sales Order saved successfully",
                    soId = header.Id,
                    soDate = header.SoDate,
                    apvCode = header.ApvCode,
                    details = responseDetail
                });
            }
            catch
            {
                await trx.RollbackAsync();
                throw;
            }
        }

        [HttpGet("GetSubmitOptions")]
        public async Task<IActionResult> GetSubmitOptions()
        {
            var flowName = await _context.FlowNames
                .FirstOrDefaultAsync(x => x.FlowName1 == "SO_Export");

            if (flowName == null)
                return NotFound(new { success = false, message = "FlowName SO_Export tidak ditemukan" });

            var flowHeader = await _context.FlowHeaders
                .FirstOrDefaultAsync(x => x.FlowNameId == flowName.Id && x.Urutan == 1);

            if (flowHeader == null)
                return NotFound(new { success = false, message = "FlowHeader untuk SO_Export urutan 1 tidak ditemukan" });

            var users = await (from fd in _context.FlowDetails
                               join usr in _context.Users on fd.UserId equals usr.Id
                               where fd.FlowHdId == flowHeader.Id && usr.IsDelete != true
                               select new
                               {
                                   userId = usr.Id,
                                   displayName = string.IsNullOrWhiteSpace(usr.DisplayName) ? usr.UserName : usr.DisplayName
                               })
                               .Distinct()
                               .ToListAsync();

            if (users.Count == 0)
                return NotFound(new { success = false, message = "User approver untuk flow tidak ditemukan" });

            return Ok(new
            {
                success = true,
                flowHdId = flowHeader.Id,
                users
            });
        }

        [HttpPost("Submit")]
        public async Task<IActionResult> Submit([FromBody] SubmitSoRequest request)
        {
            if (!request.SoDate.HasValue)
                return BadRequest(new { success = false, message = "SO Date is required" });

            if (string.IsNullOrWhiteSpace(request.SoNumber))
                return BadRequest(new { success = false, message = "SO Number is required" });

            if (string.IsNullOrWhiteSpace(request.ContractNumber))
                return BadRequest(new { success = false, message = "Contract Number is required" });

            if (!request.BuyerId.HasValue)
                return BadRequest(new { success = false, message = "Buyer is required" });

            if (!request.FlowHdId.HasValue)
                return BadRequest(new { success = false, message = "FlowHeader is required" });

            var submittedIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(submittedIdClaim, out var submittedId))
                return BadRequest(new { success = false, message = "Submitted user tidak valid" });

            var loginName = User.FindFirstValue(ClaimTypes.Name) ?? "System";
            var now = DateTime.Now;

            var flowUsers = await _context.FlowDetails
                .Where(x => x.FlowHdId == request.FlowHdId && x.UserId.HasValue)
                .Select(x => x.UserId!.Value)
                .Distinct()
                .ToListAsync();

            if (flowUsers.Count == 0)
                return BadRequest(new { success = false, message = "Approver user tidak ditemukan" });

            Guid assignedUserId;
            if (flowUsers.Count == 1)
            {
                assignedUserId = flowUsers[0];
            }
            else
            {
                if (!request.SelectedUserId.HasValue || !flowUsers.Contains(request.SelectedUserId.Value))
                    return BadRequest(new { success = false, message = "Approver user wajib dipilih" });

                assignedUserId = request.SelectedUserId.Value;
            }

            await using var trx = await _context.Database.BeginTransactionAsync();

            try
            {
                Soheader header;
                string? originalSoNo = request.SoNumber;

                if (request.SoId.HasValue)
                {
                    header = await _context.Soheaders.FirstOrDefaultAsync(x => x.Id == request.SoId.Value && x.IsDelete != true);
                    if (header == null)
                        return NotFound(new { success = false, message = "Sales Order not found" });

                    originalSoNo = header.SoNo;
                    header.SoNo = request.SoNumber;
                    header.ContNo = request.ContractNumber;
                    header.SoDate = request.SoDate;
                    header.BuyerId = request.BuyerId;
                    header.RevNo = request.RevNo;
                    header.ApvCode = "S";
                    header.FlowId = request.FlowHdId;
                    header.RevDate = now;
                    header.ModifiedBy = loginName;
                    header.ModifiedDate = now;
                }
                else
                {
                    header = new Soheader
                    {
                        Id = Guid.NewGuid(),
                        SoNo = request.SoNumber,
                        ContNo = request.ContractNumber,
                        SoDate = request.SoDate,
                        BuyerId = request.BuyerId,
                        RevNo = request.RevNo,
                        ApvCode = "S",
                        FlowId = request.FlowHdId,
                        RevDate = now,
                        IsDelete = false,
                        CreatedBy = loginName,
                        CreatedDate = now
                    };

                    _context.Soheaders.Add(header);
                }

                var incomingDetails = request.Details ?? new List<SaveSoDetailRequest>();

                foreach (var item in incomingDetails)
                {
                    if (!item.SoDtId.HasValue)
                    {
                        if (item.IsDeleted || !item.ProductId.HasValue)
                            continue;

                        _context.Sodetails.Add(new Sodetail
                        {
                            Id = Guid.NewGuid(),
                            SoHdId = header.Id,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            Packing = item.Packing,
                            StuffingDate = item.Stuffing,
                            Destination = item.Destination,
                            SpcConditon = item.SpecialCondition,
                            Note = item.Note
                        });

                        continue;
                    }

                    var detail = await _context.Sodetails.FirstOrDefaultAsync(x => x.Id == item.SoDtId.Value && x.SoHdId == header.Id);
                    if (detail == null)
                        continue;

                    if (item.IsDeleted)
                    {
                        var productCode = await _context.Products
                            .Where(x => x.Id == detail.ProductId)
                            .Select(x => x.ProductCode)
                            .FirstOrDefaultAsync();

                        var revisions = await _context.SoRevHistories
                            .Where(x => x.SoNo == header.SoNo && x.ProductCode == productCode)
                            .ToListAsync();

                        if (revisions.Count > 0)
                        {
                            _context.SoRevHistories.RemoveRange(revisions);
                        }

                        _context.Sodetails.Remove(detail);
                        continue;
                    }

                    detail.ProductId = item.ProductId;
                    detail.Quantity = item.Quantity;
                    detail.Packing = item.Packing;
                    detail.StuffingDate = item.Stuffing;
                    detail.Destination = item.Destination;
                    detail.SpcConditon = item.SpecialCondition;
                    detail.Note = item.Note;
                }

                if (request.SourceSoId.HasValue)
                {
                    var sourceHeader = await _context.Soheaders.FirstOrDefaultAsync(x => x.Id == request.SourceSoId.Value && x.IsDelete != true);
                    if (sourceHeader != null)
                    {
                        sourceHeader.ApvCode = "O";
                        sourceHeader.ModifiedBy = loginName;
                        sourceHeader.ModifiedDate = now;
                    }
                }

                var submitterFlowHdId = await _context.FlowDetails
                    .Where(x => x.UserId == submittedId)
                    .Select(x => x.FlowHdId)
                    .FirstOrDefaultAsync();

                var approverDisplayName = await _context.Users
                    .Where(x => x.Id == assignedUserId)
                    .Select(x => string.IsNullOrWhiteSpace(x.DisplayName) ? x.UserName : x.DisplayName)
                    .FirstOrDefaultAsync();

                var nextSequence = (await _context.ApvHistories
                    .Where(x => x.RequestId == header.Id)
                    .MaxAsync(x => (int?)x.Sequence) ?? -1) + 1;

                var activeTaskNumbers = new[] { originalSoNo, header.SoNo, request.SoNumber }
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x!)
                    .Distinct()
                    .ToList();

                var existingActiveTasks = await _context.UserTasks
                    .Where(x => x.TaskType == "SO_Export"
                        && x.TaskNo != null
                        && activeTaskNumbers.Contains(x.TaskNo!))
                    .ToListAsync();

                if (existingActiveTasks.Count > 0)
                {
                    _context.UserTasks.RemoveRange(existingActiveTasks);
                }

                _context.UserTasks.Add(new UserTask
                {
                    Id = Guid.NewGuid(),
                    TaskDate = now,
                    TaskNo = request.SoNumber,
                    SubmittedId = submittedId,
                    UserId = assignedUserId,
                    TaskType = "SO_Export"
                });

                _context.ApvHistories.Add(new ApvHistory
                {
                    Id = Guid.NewGuid(),
                    RequestId = header.Id,
                    UserId = submittedId,
                    FlowHdId = submitterFlowHdId,
                    ApvStatus = header.ApvCode,
                    ApvDate = now,
                    Comment = header.ApvCode == "S"
                        ? $"Form has been sent and waiting approval from '{approverDisplayName ?? assignedUserId.ToString()}'"
                        : null,
                    Sequence = nextSequence
                });

                await _context.SaveChangesAsync();
                await trx.CommitAsync();

                return Ok(new
                {
                    success = true,
                    message = "Sales Order submitted successfully",
                    soId = header.Id,
                    apvCode = header.ApvCode
                });
            }
            catch
            {
                await trx.RollbackAsync();
                throw;
            }
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var so = await _context.Soheaders.FirstOrDefaultAsync(x => x.Id == id && x.IsDelete != true);
            if (so == null)
                return NotFound(new { success = false, message = "Sales Order not found" });

            so.IsDelete = true;
            so.ModifiedBy = User.FindFirstValue(ClaimTypes.Name) ?? "System";
            so.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Sales Order deleted successfully" });
        }

        [HttpGet("GetRevisions")]
        public async Task<IActionResult> GetRevisions(string soNo, string? productCode)
        {
            if (string.IsNullOrWhiteSpace(soNo))
                return BadRequest(new { success = false, message = "SO Number is required" });

            var query = _context.SoRevHistories
                .Where(x => x.SoNo == soNo && x.IsDelete != true);

            if (!string.IsNullOrWhiteSpace(productCode))
            {
                query = query.Where(x => x.ProductCode == productCode);
            }

            var revisions = await query
                .OrderByDescending(x => x.SubmitDate ?? x.CreatedDate)
                .Select(x => new
                {
                    revId = x.Id,
                    submitDate = x.SubmitDate,
                    note = x.Note,
                    isDraft = x.IsDraft,
                    createdBy = x.CreatedBy,
                    createdDate = x.CreatedDate,
                    modifiedBy = x.ModifiedBy,
                    modifiedDate = x.ModifiedDate
                })
                .ToListAsync();

            return Ok(revisions);
        }

        [HttpPost("SaveRevision")]
        public async Task<IActionResult> SaveRevision([FromBody] SaveRevisionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SoNo))
                return BadRequest(new { success = false, message = "SO Number is required" });

            if (string.IsNullOrWhiteSpace(request.Note))
                return BadRequest(new { success = false, message = "Revision note is required" });

            var loginName = User.FindFirstValue(ClaimTypes.Name) ?? "System";
            var now = DateTime.Now;
            var isDraft = request.IsDraft == true;

            var entity = new SoRevHistory
            {
                Id = Guid.NewGuid(),
                SoNo = request.SoNo,
                ProductCode = string.IsNullOrWhiteSpace(request.ProductCode) ? null : request.ProductCode,
                SubmitDate = isDraft ? null : now,
                Note = request.Note,
                IsDelete = false,
                IsDraft = isDraft,
                CreatedBy = loginName,
                CreatedDate = now
            };

            _context.SoRevHistories.Add(entity);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Revision saved successfully" });
        }

        [HttpPut("UpdateRevision/{id}")]
        public async Task<IActionResult> UpdateRevision(Guid id, [FromBody] SaveRevisionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SoNo))
                return BadRequest(new { success = false, message = "SO Number is required" });

            if (string.IsNullOrWhiteSpace(request.Note))
                return BadRequest(new { success = false, message = "Revision note is required" });

            var entity = await _context.SoRevHistories.FirstOrDefaultAsync(x => x.Id == id && x.IsDelete != true);
            if (entity == null)
                return NotFound(new { success = false, message = "Revision not found" });

            var isDraft = request.IsDraft == true;

            entity.SoNo = request.SoNo;
            entity.ProductCode = string.IsNullOrWhiteSpace(request.ProductCode) ? null : request.ProductCode;
            entity.Note = request.Note;
            entity.SubmitDate = isDraft ? null : DateTime.Now;
            entity.IsDraft = isDraft;
            entity.ModifiedBy = User.FindFirstValue(ClaimTypes.Name) ?? "System";
            entity.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Revision updated successfully" });
        }

        [HttpDelete("CancelRevision/{id}")]
        [HttpDelete("DeleteRevision/{id}")]
        public async Task<IActionResult> DeleteRevision(Guid id)
        {
            var entity = await _context.SoRevHistories.FirstOrDefaultAsync(x => x.Id == id && x.IsDelete != true);
            if (entity == null)
                return NotFound(new { success = false, message = "Revision not found" });

            entity.IsDelete = true;
            entity.ModifiedBy = User.FindFirstValue(ClaimTypes.Name) ?? "System";
            entity.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Revision deleted successfully" });
        }

        public class SaveSoRequest
        {
            public Guid? SoId { get; set; }
            public DateTime? SoDate { get; set; }
            public string? SoNumber { get; set; }
            public string? ContractNumber { get; set; }
            public Guid? BuyerId { get; set; }
            public int? RevNo { get; set; }
            public List<SaveSoDetailRequest>? Details { get; set; }
        }

        public class SubmitSoRequest : SaveSoRequest
        {
            public Guid? FlowHdId { get; set; }
            public Guid? SelectedUserId { get; set; }
            public Guid? SourceSoId { get; set; }
        }

        public class SaveSoDetailRequest
        {
            public Guid? SoDtId { get; set; }
            public Guid? ProductId { get; set; }
            public string? Quantity { get; set; }
            public string? Packing { get; set; }
            public string? Stuffing { get; set; }
            public string? Destination { get; set; }
            public string? SpecialCondition { get; set; }
            public string? Note { get; set; }
            public bool IsDeleted { get; set; }
        }

        public class SaveRevisionRequest
        {
            public string? SoNo { get; set; }
            public string? ProductCode { get; set; }
            public string? Note { get; set; }
            public bool? IsDraft { get; set; }
        }
    }
}
