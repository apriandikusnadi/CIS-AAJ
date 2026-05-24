using CIS.DTO;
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

    public class MethodController : Controller
    {
        private readonly appContext _context;

        public MethodController(appContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            var userRole = User.FindFirstValue("Method of Parameter");
            if (userRole == "True")
            {
                return View();
            }
            return RedirectToAction("Error", "Home");
        }

        // READ (List)
        [HttpGet("GetList")]
        public async Task<IActionResult> GetList()
        {
            var methods = await _context.MasterMethods
                .Where(p => !p.IsDelete.HasValue || p.IsDelete == false)
                .Select(p => new MethodDto
                {
                    MethodId = p.Id,
                    MethodName = p.Method,
                    Note = p.Note,
                    CreatedBy = p.CreatedBy,
                    CreatedDate = p.CreatedDate,
                    ModifiedBy = p.ModifiedBy,
                    ModifiedDate = p.ModifiedDate
                })
                .ToListAsync();

            //return Ok(new { success = true, message = "Parameter list retrieved", data = parameters });
            return Ok(methods);
        }

        // READ (Single)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var method = await _context.MasterMethods.FindAsync(id);
            if (method == null || method.IsDelete == true)
                return NotFound(new { success = false, message = "Method not found" });

            var dto = new MethodDto
            {
                MethodId = method.Id,
                MethodName = method.Method,
                Note = method.Note,
                CreatedBy = method.CreatedBy,
                CreatedDate = method.CreatedDate,
                ModifiedBy = method.ModifiedBy,
                ModifiedDate = method.ModifiedDate
            };

            return Ok(new { success = true, message = "Method retrieved", data = dto });
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] MethodDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MethodName))
                return BadRequest(new { success = false, message = "Method Name is required" });

            // Check for duplicate method name (case-insensitive) excluding deleted items
            var nameToCheck = dto.MethodName.Trim().ToLower();
            var exists = await _context.MasterMethods.AnyAsync(p => p.IsDelete != true && p.Method.ToLower() == nameToCheck);
            if (exists)
                return BadRequest(new { success = false, message = "Method name already exists." });

            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var method = new MasterMethod
            {
                Id = Guid.NewGuid(),
                Method = dto.MethodName,
                Note = dto.Note,
                CreatedBy = loginName,
                CreatedDate = DateTime.Now,
                IsDelete = false
            };

            _context.MasterMethods.Add(method);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Method added successfully" });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] MethodDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MethodName))
                return BadRequest(new { success = false, message = "Method Name is required" });

            // Check for duplicate method name (case-insensitive) for other records
            var nameToCheck = dto.MethodName.Trim().ToLower();
            var exists = await _context.MasterMethods.AnyAsync(p => p.IsDelete != true && p.Id != id && p.Method.ToLower() == nameToCheck);
            if (exists)
                return BadRequest(new { success = false, message = "Method name already exists." });

            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var method = await _context.MasterMethods.FindAsync(id);
            if (method == null || method.IsDelete == true)
                return NotFound(new { success = false, message = "Method not found" });

            method.Method = dto.MethodName;
            method.Note = dto.Note;
            method.ModifiedBy = loginName;
            method.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Method updated successfully" });
        }

        // DELETE (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var method = await _context.MasterMethods.FindAsync(id);
            if (method == null || method.IsDelete == true)
                return NotFound(new { success = false, message = "Method not found" });

            method.IsDelete = true;
            method.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Method deleted successfully" });
        }

    }
}
