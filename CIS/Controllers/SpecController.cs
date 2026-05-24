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

    public class SpecController : Controller
    {
        private readonly appContext _context;

        public SpecController(appContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userRole = User.FindFirstValue("Spec of Parameter");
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
            var specs = await _context.MasterSpecs
                .Where(p => !p.IsDelete.HasValue || p.IsDelete == false)
                .Select(p => new SpecDto
                {
                    SpecId = p.Id,
                    SpecName = p.SpecName,
                    Note = p.Note,
                    CreatedBy = p.CreatedBy,
                    CreatedDate = p.CreatedDate,
                    ModifiedBy = p.ModifiedBy,
                    ModifiedDate = p.ModifiedDate
                })
                .ToListAsync();

            //return Ok(new { success = true, message = "Parameter list retrieved", data = parameters });
            return Ok(specs);
        }

        // READ (Single)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var spec = await _context.MasterSpecs.FindAsync(id);
            if (spec == null || spec.IsDelete == true)
                return NotFound(new { success = false, message = "Spec not found" });
            var dto = new SpecDto
            {
                SpecId = spec.Id,
                SpecName = spec.SpecName,
                Note = spec.Note,
                CreatedBy = spec.CreatedBy,
                CreatedDate = spec.CreatedDate,
                ModifiedBy = spec.ModifiedBy,
                ModifiedDate = spec.ModifiedDate
            };

            return Ok(new { success = true, message = "Spec retrieved", data = dto });
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] SpecDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.SpecName))
                return BadRequest(new { success = false, message = "Spec Name is required" });

            // Check for duplicate spec name (case-insensitive) excluding deleted items
            var nameToCheck = dto.SpecName.Trim().ToLower();
            var exists = await _context.MasterSpecs.AnyAsync(p => p.IsDelete != true && p.SpecName.ToLower() == nameToCheck);
            if (exists)
                return BadRequest(new { success = false, message = "Spec name already exists." });

            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var spec = new MasterSpec
            {
                Id = Guid.NewGuid(),
                SpecName = dto.SpecName,
                Note = dto.Note,
                CreatedBy = loginName,
                CreatedDate = DateTime.Now,
                IsDelete = false
            };

            _context.MasterSpecs.Add(spec);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Spec added successfully" });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] SpecDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.SpecName))
                return BadRequest(new { success = false, message = "Spec Name is required" });

            // Check for duplicate spec name (case-insensitive) for other records
            var nameToCheck = dto.SpecName.Trim().ToLower();
            var exists = await _context.MasterSpecs.AnyAsync(p => p.IsDelete != true && p.Id != id && p.SpecName    .ToLower() == nameToCheck);
            if (exists)
                return BadRequest(new { success = false, message = "Spec name already exists." });

            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var spec = await _context.MasterSpecs.FindAsync(id);
            if (spec == null || spec.IsDelete == true)
                return NotFound(new { success = false, message = "Spec not found" });

            spec.SpecName = dto.SpecName;
            spec.Note = dto.Note;
            spec.ModifiedBy = loginName;
            spec.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Spec updated successfully" });
        }

        // DELETE (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var spec = await _context.MasterSpecs.FindAsync(id);
            if (spec == null || spec.IsDelete == true)
                return NotFound(new { success = false, message = "Spec not found" });

            spec.IsDelete = true;
            spec.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Spec deleted successfully" });
        }


    }
}
