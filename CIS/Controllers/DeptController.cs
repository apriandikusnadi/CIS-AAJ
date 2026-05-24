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

    public class DeptController : Controller
    {
        //private static List<DeptDto> _departments = new List<DeptDto>();
        private readonly appContext _context;

        public DeptController(appContext context)
        {
            _context = context;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var depts = await _context.Departments
                .Where(d => d.IsDelete == false).Select(d => new DeptDto
                {
                    DeptId = d.Id,
                    DeptName = d.DeptName,
                    CreatedBy = d.CreatedBy,
                    CreatedDate = d.CreatedDate,
                    ModifiedBy = d.ModifiedBy,
                    ModifiedDate = d.ModifiedDate

                })
                .ToListAsync();

            return Ok(depts);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var dept = await _context.Departments
                .Where(d => d.Id == id)
                .Select(d => new DeptDto
                {
                    DeptId = d.Id,
                    DeptName = d.DeptName,
                    CreatedBy = d.CreatedBy,
                    CreatedDate = d.CreatedDate,
                    ModifiedBy = d.ModifiedBy,
                    ModifiedDate = d.ModifiedDate

                })
                .FirstOrDefaultAsync();

            if (dept == null) return NotFound();
            return Ok(dept);
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] DeptDto dto)
        {
            var loginName = User.FindFirstValue(ClaimTypes.Name);
            if (dto == null) return BadRequest();

            if (dto.DeptId == null || dto.DeptId == Guid.Empty)  //add new
            {
                var dept = new Department
                {
                    Id = Guid.NewGuid(),
                    DeptName = dto.DeptName,
                    CreatedBy = loginName,
                    CreatedDate = DateTime.Now,
                    IsDelete = false

                };
                _context.Departments.Add(dept);
            }
            else  //update
            {
                var dept = await _context.Departments.FindAsync(dto.DeptId);
                if (dept == null) return NotFound();

                dept.DeptName = dto.DeptName;
                dept.ModifiedBy = loginName;
                dept.ModifiedDate = DateTime.Now;

                _context.Departments.Update(dept);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var dept = await _context.Departments.FindAsync(id);
            if (dept == null) return NotFound();

            dept.IsDelete = true; // tandai sebagai delete
            _context.Departments.Update(dept);
            //_context.Departments.Remove(dept);
            await _context.SaveChangesAsync();

            return Ok();
        }


        //[HttpGet("GetAll")]
        //public IActionResult GetAll()
        //{
        //    return Ok(new { data = _departments });
        //    //return Ok(_departments);
        //}

        //// GET: api/department/{id}
        //[HttpGet("{id}")]
        //public IActionResult GetById(Guid id)
        //{
        //    var dept = _departments.FirstOrDefault(d => d.DeptId == id);
        //    if (dept == null) return NotFound();
        //    return Ok(dept);
        //}

        //// POST: api/department
        //[HttpPost]
        //public IActionResult Add([FromBody] DeptDto dto)
        //{
        //    dto.DeptId = Guid.NewGuid();
        //    _departments.Add(dto);
        //    return Ok(dto);
        //}

        //// PUT: api/department/{id}
        //[HttpPut("{id}")]
        //public IActionResult Update(Guid id, [FromBody] DeptDto dto)
        //{
        //    var dept = _departments.FirstOrDefault(d => d.DeptId == id);
        //    if (dept == null) return NotFound();

        //    dept.DeptName = dto.DeptName;
        //    return Ok(dept);
        //}

        //// DELETE: api/department/{id}
        //[HttpDelete("{id}")]
        //public IActionResult Delete(Guid id)
        //{
        //    var dept = _departments.FirstOrDefault(d => d.DeptId == id);
        //    if (dept == null) return NotFound();

        //    _departments.Remove(dept);
        //    return Ok();
        //}

        public IActionResult Index()
        {
            var userRole = User.FindFirstValue("Department");
            if (userRole == "True")
            {
                return View();
            }
            return RedirectToAction("Error", "Home");
        }
    }
}
