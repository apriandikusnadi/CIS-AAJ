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

    public class BuyerController : Controller
    {

        private readonly appContext _context;

        public BuyerController(appContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userRole = User.FindFirstValue("Buyer");
            if (userRole == "True")
            {
                return View();
            }
            return RedirectToAction("Error", "Home");
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] BuyerDto dto)
        {
            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var buyer = new Buyer
            {
                Id = Guid.NewGuid(),
                BuyerName = dto.BuyerName,
                Location = dto.Location,
                CreatedBy = loginName,
                CreatedDate = DateTime.Now,
                IsDelete = false
            };

            _context.Buyers.Add(buyer);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Buyer added successfully" });
        }

        // READ (List)
        [HttpGet("GetList")]
        public async Task<IActionResult> GetList()
        {
            var buyers = await _context.Buyers
                .Where(b => !b.IsDelete.HasValue || b.IsDelete == false)
                .Select(b => new BuyerDto
                {
                    BuyerId = b.Id,
                    BuyerName = b.BuyerName,
                    Location = b.Location,
                    CreatedBy = b.CreatedBy,
                    CreatedDate = b.CreatedDate,
                    ModifiedBy = b.ModifiedBy,
                    ModifiedDate = b.ModifiedDate
                })
                .ToListAsync();

            //return Ok(new { success = true, message = "Buyer list retrieved", data = buyers });
            return Ok(buyers);

        }

        // READ (Single)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var buyer = await _context.Buyers.FindAsync(id);
            if (buyer == null || buyer.IsDelete == true)
                return NotFound(new { success = false, message = "Buyer not found" });

            var dto = new BuyerDto
            {
                BuyerId = buyer.Id,
                BuyerName = buyer.BuyerName,
                Location = buyer.Location,
                CreatedBy = buyer.CreatedBy,
                CreatedDate = buyer.CreatedDate,
                ModifiedBy = buyer.ModifiedBy,
                ModifiedDate = buyer.ModifiedDate
            };

            return Ok(new { success = true, message = "Buyer retrieved", data = dto });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] BuyerDto dto)
        {
            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var buyer = await _context.Buyers.FindAsync(id);
            if (buyer == null || buyer.IsDelete == true)
                return NotFound(new { success = false, message = "Buyer not found" });

            buyer.BuyerName = dto.BuyerName;
            buyer.Location = dto.Location;
            buyer.ModifiedBy = loginName;
            buyer.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Buyer updated successfully" });
        }

        // DELETE (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var buyer = await _context.Buyers.FindAsync(id);
            if (buyer == null || buyer.IsDelete == true)
                return NotFound(new { success = false, message = "Buyer not found" });

            buyer.IsDelete = true;
            buyer.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Buyer deleted successfully" });
        }

    }
}
