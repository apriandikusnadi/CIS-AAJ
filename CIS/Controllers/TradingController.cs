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

    public class TradingController : Controller
    {
        private readonly appContext _context;

        public TradingController(appContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userRole = User.FindFirstValue("Trading");
            if (userRole == "True")
            {
                return View();
            }
            return RedirectToAction("Error", "Home");
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] TradingDto dto)
        {

            if (string.IsNullOrWhiteSpace(dto.TraderName))
                return BadRequest(new { success = false, message = "Trader Name is required" });

            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var trader = new Trading
            {
                Id = Guid.NewGuid(),
                Trader = dto.TraderName,
                Location = dto.Location,
                CreatedBy = loginName,
                CreatedDate = DateTime.Now,
                IsDelete = false
            };

            _context.Tradings.Add(trader);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Trader added successfully" });
        }

        // READ (List)
        [HttpGet("GetList")]
        public async Task<IActionResult> GetList()
        {
            var traders = await _context.Tradings
                .Where(t => !t.IsDelete.HasValue || t.IsDelete == false)
                .Select(t => new TradingDto
                {
                    TraderId = t.Id,
                    TraderName = t.Trader,
                    Location = t.Location,
                    CreatedBy = t.CreatedBy,
                    CreatedDate = t.CreatedDate,
                    ModifiedBy = t.ModifiedBy,
                    ModifiedDate = t.ModifiedDate
                })
                .ToListAsync();

            //return Ok(new { success = true, message = "Trader list retrieved", data = traders });
            return Ok(traders);
        }

        // READ (Single)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var trader = await _context.Tradings.FindAsync(id);
            if (trader == null || trader.IsDelete == true)
                return NotFound(new { success = false, message = "Trader not found" });

            var dto = new TradingDto
            {
                TraderId = trader.Id,
                TraderName = trader.Trader,
                Location = trader.Location,
                CreatedBy = trader.CreatedBy,
                CreatedDate = trader.CreatedDate,
                ModifiedBy = trader.ModifiedBy,
                ModifiedDate = trader.ModifiedDate
            };

            return Ok(new { success = true, message = "Trader retrieved", data = dto });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] TradingDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.TraderName))
                return BadRequest(new { success = false, message = "Trader Name is required" });

            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var trader = await _context.Tradings.FindAsync(id);
            if (trader == null || trader.IsDelete == true)
                return NotFound(new { success = false, message = "Trader not found" });

            trader.Trader = dto.TraderName;
            trader.Location = dto.Location;
            trader.ModifiedBy = loginName;
            trader.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Trader updated successfully" });
        }

        // DELETE (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var trader = await _context.Tradings.FindAsync(id);
            if (trader == null || trader.IsDelete == true)
                return NotFound(new { success = false, message = "Trader not found" });

            trader.IsDelete = true;
            trader.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Trader deleted successfully" });
        }

    }
}
