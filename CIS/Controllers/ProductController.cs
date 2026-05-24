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
    public class ProductController : Controller
    {

        private readonly appContext _context;

        public ProductController(appContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userRole = User.FindFirstValue("Product");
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
            var products = await _context.Products
                .Where(p => !p.IsDelete.HasValue || p.IsDelete == false)
                .Select(p => new ProductDto
                {
                    PrdId = p.Id,
                    PrdName = p.ProductName,
                    PrdCode = p.ProductCode,
                    Note = p.Note,
                    CreatedBy = p.CreatedBy,
                    CreatedDate = p.CreatedDate,
                    ModifiedBy = p.ModifiedBy,
                    ModifiedDate = p.ModifiedDate
                })
                .ToListAsync();

            //return Ok(new { success = true, message = "Product list retrieved", data = products });
            return Ok(products);
        }

        // READ (Single)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null || product.IsDelete == true)
                return NotFound(new { success = false, message = "Product not found" });

            var dto = new ProductDto
            {
                PrdId = product.Id,
                PrdName = product.ProductName,
                PrdCode = product.ProductCode,
                Note = product.Note,
                CreatedBy = product.CreatedBy,
                CreatedDate = product.CreatedDate,
                ModifiedBy = product.ModifiedBy,
                ModifiedDate = product.ModifiedDate
            };

            return Ok(new { success = true, message = "Product retrieved", data = dto });
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.PrdName))
                return BadRequest(new { success = false, message = "Product Name is required" });

            if (string.IsNullOrWhiteSpace(dto.PrdCode))
                return BadRequest(new { success = false, message = "Product Code is required" });

            // Check for duplicate product code (case insensitive)
            var normalizedCode = dto.PrdCode.Trim().ToLower();
            var existingProduct = await _context.Products
                .FirstOrDefaultAsync(p => (p.ProductCode ?? string.Empty).ToLower() == normalizedCode && (!p.IsDelete.HasValue || p.IsDelete == false));

            if (existingProduct != null)
                return BadRequest(new { success = false, message = "Product Code already exists" });

            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var product = new Product
            {
                Id = Guid.NewGuid(),
                ProductName = dto.PrdName,
                ProductCode = dto.PrdCode,
                Note = dto.Note,
                CreatedBy = loginName,
                CreatedDate = DateTime.Now,
                IsDelete = false
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Product added successfully", data = new { prdId = product.Id } });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.PrdName))
                return BadRequest(new { success = false, message = "Product Name is required" });

            if (string.IsNullOrWhiteSpace(dto.PrdCode))
                return BadRequest(new { success = false, message = "Product Code is required" });

            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var product = await _context.Products.FindAsync(id);
            if (product == null || product.IsDelete == true)
                return NotFound(new { success = false, message = "Product not found" });

            // Check for duplicate product code (case insensitive) - exclude current product
            var normalizedCode = dto.PrdCode.Trim().ToLower();
            var existingProduct = await _context.Products
                .FirstOrDefaultAsync(p => (p.ProductCode ?? string.Empty).ToLower() == normalizedCode 
                    && p.Id != id 
                    && (!p.IsDelete.HasValue || p.IsDelete == false));

            if (existingProduct != null)
                return BadRequest(new { success = false, message = "Product Code already exists" });

            product.ProductName = dto.PrdName;
            product.ProductCode = dto.PrdCode;
            product.Note = dto.Note;
            product.ModifiedBy = loginName;
            product.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Product updated successfully" });
        }

        // DELETE (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null || product.IsDelete == true)
                return NotFound(new { success = false, message = "Product not found" });

            product.IsDelete = true;
            product.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Product deleted successfully" });
        }

        #region Product Parameters

        // GET Product Parameters by Product ID
        [HttpGet("{productId}/Parameters")]
        public async Task<IActionResult> GetProductParameters(Guid productId)
        {
            var parameters = await _context.ProductParameters
                .Where(pp => pp.ProductId == productId)
                .Include(pp => pp.Param)
                .Include(pp => pp.Method)
                .Include(pp => pp.Unit)
                .Include(pp => pp.Spec)
                .Select(pp => new ProductParameterDto
                {
                    Id = pp.Id,
                    ProductId = pp.ProductId.Value,
                    ParamId = pp.ParamId.Value,
                    MethodId = pp.MethodId.Value,
                    UnitId = pp.UnitId.Value,
                    SpecId = pp.SpecId.Value,
                    ParamName = pp.Param.Parameter,
                    MethodName = pp.Method.Method,
                    UnitName = pp.Unit.Unit,
                    SpecName = pp.Spec.SpecName
                })
                .ToListAsync();

            return Ok(parameters);
        }

        // CREATE Product Parameter
        [HttpPost("Parameter")]
        public async Task<IActionResult> AddProductParameter([FromBody] System.Text.Json.JsonElement body)
        {
            try
            {
                if (!body.TryGetProperty("productId", out var productIdProp) || !Guid.TryParse(productIdProp.GetString(), out var productId))
                    return BadRequest(new { success = false, message = "ProductId is required" });
                if (!body.TryGetProperty("paramId", out var paramIdProp) || !Guid.TryParse(paramIdProp.GetString(), out var paramId))
                    return BadRequest(new { success = false, message = "ParamId is required" });
                if (!body.TryGetProperty("methodId", out var methodIdProp) || !Guid.TryParse(methodIdProp.GetString(), out var methodId))
                    return BadRequest(new { success = false, message = "MethodId is required" });
                if (!body.TryGetProperty("unitId", out var unitIdProp) || !Guid.TryParse(unitIdProp.GetString(), out var unitId))
                    return BadRequest(new { success = false, message = "UnitId is required" });
                if (!body.TryGetProperty("specId", out var specIdProp) || !Guid.TryParse(specIdProp.GetString(), out var specId))
                    return BadRequest(new { success = false, message = "SpecId is required" });

                var productParam = new ProductParameter
                {
                    Id = Guid.NewGuid(),
                    ProductId = productId,
                    ParamId = paramId,
                    MethodId = methodId,
                    UnitId = unitId,
                    SpecId = specId
                };

                _context.ProductParameters.Add(productParam);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Product Parameter added successfully" });
            }
            catch (DbUpdateException dbEx)
            {
                System.Console.WriteLine($"Database Error: {dbEx.Message}");
                System.Console.WriteLine($"Inner Exception: {dbEx.InnerException?.Message}");
                return BadRequest(new { success = false, message = "Database error: " + dbEx.InnerException?.Message });
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error in AddProductParameter: {ex.Message}");
                System.Console.WriteLine($"Stack: {ex.StackTrace}");
                return BadRequest(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // UPDATE Product Parameter
        [HttpPut("Parameter/{id}")]
        public async Task<IActionResult> UpdateProductParameter(Guid id, [FromBody] System.Text.Json.JsonElement body)
        {
            try
            {
                if (!body.TryGetProperty("paramId", out var paramIdProp) || !Guid.TryParse(paramIdProp.GetString(), out var paramId))
                    return BadRequest(new { success = false, message = "ParamId is required" });
                if (!body.TryGetProperty("methodId", out var methodIdProp) || !Guid.TryParse(methodIdProp.GetString(), out var methodId))
                    return BadRequest(new { success = false, message = "MethodId is required" });
                if (!body.TryGetProperty("unitId", out var unitIdProp) || !Guid.TryParse(unitIdProp.GetString(), out var unitId))
                    return BadRequest(new { success = false, message = "UnitId is required" });
                if (!body.TryGetProperty("specId", out var specIdProp) || !Guid.TryParse(specIdProp.GetString(), out var specId))
                    return BadRequest(new { success = false, message = "SpecId is required" });

                var productParam = await _context.ProductParameters.FindAsync(id);
                if (productParam == null)
                    return NotFound(new { success = false, message = "Product Parameter not found" });

                productParam.ParamId = paramId;
                productParam.MethodId = methodId;
                productParam.UnitId = unitId;
                productParam.SpecId = specId;

                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Product Parameter updated successfully" });
            }
            catch (DbUpdateException dbEx)
            {
                System.Console.WriteLine($"Database Error: {dbEx.Message}");
                System.Console.WriteLine($"Inner Exception: {dbEx.InnerException?.Message}");
                return BadRequest(new { success = false, message = "Database error: " + dbEx.InnerException?.Message });
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error in UpdateProductParameter: {ex.Message}");
                System.Console.WriteLine($"Stack: {ex.StackTrace}");
                return BadRequest(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // DELETE Product Parameter
        [HttpDelete("Parameter/{id}")]
        public async Task<IActionResult> DeleteProductParameter(Guid id)
        {
            var productParam = await _context.ProductParameters.FindAsync(id);
            if (productParam == null)
                return NotFound(new { success = false, message = "Product Parameter not found" });

            _context.ProductParameters.Remove(productParam);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Product Parameter deleted successfully" });
        }

        #endregion
    }
}
