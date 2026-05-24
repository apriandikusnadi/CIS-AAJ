using CIS.DTO;
using CIS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CIS.Controllers
{
    [Authorize]

    public class UnitController : Controller
    {

        private readonly appContext _context;

        public UnitController(appContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userRole = User.FindFirstValue("Unit of Parameter");
            if (userRole == "True")
            {
                return View();
            }
            return RedirectToAction("Error", "Home");
        }

        [HttpGet("api/Unit/GetList")]
        public async Task<IActionResult> GetList()
        {
            var units = await _context.MasterUnits
                .Where(u => !u.IsDelete.HasValue || u.IsDelete == false)
                .Select(u => new UnitDto
                {
                    UnitId = u.Id,
                    UnitName = u.Unit,
                    Note = u.Note,
                    CreatedBy = u.CreatedBy,
                    CreatedDate = u.CreatedDate,
                    ModifiedBy = u.ModifiedBy,
                    ModifiedDate = u.ModifiedDate
                })
                .ToListAsync();

            return Ok(units);
        }

        [HttpGet("api/Unit/{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var unit = await _context.MasterUnits.FindAsync(id);
            if (unit == null || unit.IsDelete == true)
                return NotFound(new { success = false, message = "Unit not found" });

            var dto = new UnitDto
            {
                UnitId = unit.Id,
                UnitName = unit.Unit,
                Note = unit.Note,
                CreatedBy = unit.CreatedBy,
                CreatedDate = unit.CreatedDate,
                ModifiedBy = unit.ModifiedBy,
                ModifiedDate = unit.ModifiedDate
            };

            return Ok(new { success = true, message = "Unit retrieved", data = dto });
        }

        [HttpPost("api/Unit")]
        public async Task<IActionResult> Add([FromBody] UnitDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UnitName))
                return BadRequest(new { success = false, message = "Unit Name is required" });

            var nameToCheck = dto.UnitName.Trim().ToLower();
            var exists = await _context.MasterUnits.AnyAsync(p => p.IsDelete != true && (p.Unit ?? "").ToLower() == nameToCheck);
            if (exists)
                return BadRequest(new { success = false, message = "Unit name already exists." });

            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var unit = new MasterUnit
            {
                Id = Guid.NewGuid(),
                Unit = dto.UnitName,
                Note = dto.Note,
                CreatedBy = loginName,
                CreatedDate = DateTime.Now,
                IsDelete = false
            };

            _context.MasterUnits.Add(unit);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Unit added successfully" });
        }

        [HttpPut("api/Unit/{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UnitDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UnitName))
                return BadRequest(new { success = false, message = "Unit Name is required" });

            var nameToCheck = dto.UnitName.Trim().ToLower();
            var exists = await _context.MasterUnits.AnyAsync(p => p.IsDelete != true && p.Id != id && (p.Unit ?? "").ToLower() == nameToCheck);
            if (exists)
                return BadRequest(new { success = false, message = "Unit name already exists." });

            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var unit = await _context.MasterUnits.FindAsync(id);
            if (unit == null || unit.IsDelete == true)
                return NotFound(new { success = false, message = "Unit not found" });

            unit.Unit = dto.UnitName;
            unit.Note = dto.Note;
            unit.ModifiedBy = loginName;
            unit.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Unit updated successfully" });
        }

        [HttpDelete("api/Unit/{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var unit = await _context.MasterUnits.FindAsync(id);
            if (unit == null || unit.IsDelete == true)
                return NotFound(new { success = false, message = "Unit not found" });

            unit.IsDelete = true;
            unit.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Unit deleted successfully" });
        }
    }
}
