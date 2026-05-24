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

    public class ParameterController : Controller
    {
        private readonly appContext _context;

        public ParameterController(appContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userRole = User.FindFirstValue("Parameter of Product");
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
            var parameters = await _context.MasterParameters
                .Where(p => !p.IsDelete.HasValue || p.IsDelete == false)
                .Select(p => new ParameterDto
                {
                    ParamId = p.Id,
                    ParamName = p.Parameter,
                    Note = p.Note,
                    CreatedBy = p.CreatedBy,
                    CreatedDate = p.CreatedDate,
                    ModifiedBy = p.ModifiedBy,
                    ModifiedDate = p.ModifiedDate
                })
                .ToListAsync();

            //return Ok(new { success = true, message = "Parameter list retrieved", data = parameters });
            return Ok(parameters);
        }

        // READ (Single)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var param = await _context.MasterParameters.FindAsync(id);
            if (param == null || param.IsDelete == true)
                return NotFound(new { success = false, message = "Parameter not found" });

            var dto = new ParameterDto
            {
                ParamId = param.Id,
                ParamName = param.Parameter,
                Note = param.Note,
                CreatedBy = param.CreatedBy,
                CreatedDate = param.CreatedDate,
                ModifiedBy = param.ModifiedBy,
                ModifiedDate = param.ModifiedDate
            };

            return Ok(new { success = true, message = "Parameter retrieved", data = dto });
        }


        // CREATE
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ParameterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ParamName))
                return BadRequest(new { success = false, message = "Parameter Name is required" });

            // Check for duplicate parameter name (case-insensitive) excluding deleted items
            var nameToCheck = dto.ParamName.Trim().ToLower();
            var exists = await _context.MasterParameters.AnyAsync(p => p.IsDelete != true && p.Parameter.ToLower() == nameToCheck);
            if (exists)
                return BadRequest(new { success = false, message = "Parameter name already exists." });

            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var param = new MasterParameter
            {
                Id = Guid.NewGuid(),
                Parameter = dto.ParamName,
                Note = dto.Note,
                CreatedBy = loginName,
                CreatedDate = DateTime.Now,
                IsDelete = false
            };

            _context.MasterParameters.Add(param);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Parameter added successfully" });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ParameterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ParamName))
                return BadRequest(new { success = false, message = "Parameter Name is required" });

            // Check for duplicate parameter name (case-insensitive) for other records
            var nameToCheck = dto.ParamName.Trim().ToLower();
            var exists = await _context.MasterParameters.AnyAsync(p => p.IsDelete != true && p.Id != id && p.Parameter.ToLower() == nameToCheck);
            if (exists)
                return BadRequest(new { success = false, message = "Parameter name already exists." });

            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var param = await _context.MasterParameters.FindAsync(id);
            if (param == null || param.IsDelete == true)
                return NotFound(new { success = false, message = "Parameter not found" });

            param.Parameter = dto.ParamName;
            param.Note = dto.Note;
            param.ModifiedBy = loginName;
            param.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Parameter updated successfully" });
        }

        // DELETE (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var param = await _context.MasterParameters.FindAsync(id);
            if (param == null || param.IsDelete == true)
                return NotFound(new { success = false, message = "Parameter not found" });

            param.IsDelete = true;
            param.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Parameter deleted successfully" });
        }

    }
}
