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
    public class RolesController : Controller
    {

        private readonly appContext _context;

        public RolesController(appContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            var userRole = User.FindFirstValue("User Setting");
            if (userRole == "True")
            {
                return View();
            }
            return RedirectToAction("Error", "Home");
        }

        // GET: api/roles/menus
        [HttpGet("menus")]
        public async Task<IActionResult> GetMenus()  //load saat add new
        {
            var menus = await _context.MenuItems
                .OrderBy(m => m.Sorting)
                .Select(m => new {
                    idRole = (Guid?)null,
                    idMenu = m.Id,
                    sortNumber = m.Sorting,
                    mainMenu = m.MainMenu,
                    itemMenu = m.ItemMenu,
                    isOpen = false,
                    isAdd = false,
                    isEdit = false,
                    isDelete = false
                })
                .ToListAsync();

            return Ok(new { data = menus });
        }

        // GET: api/roles/GetList
        [HttpGet("GetList")]
        public async Task<IActionResult> GetList()  //from role header
        {
            var roles = await _context.UserRoleHds
                .Select(r => new {
                    idRoleHd = r.Id,
                    roleName = r.RoleName,
                    createdBy = r.CreatedBy,
                    createdDate = r.CreatedDate,
                    modifiedBy = r.ModifiedBy,
                    modifiedDate = r.ModifiedDate
                })
                .OrderBy(r => r.roleName)
                .ToListAsync();

            return Ok(roles);
        }


        // GET: api/roles/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRole(Guid id)  //load saat edit
        {
            var roleHd = await _context.UserRoleHds
                .Include(r => r.UserRoleDts)
                .ThenInclude(d => d.Menu)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (roleHd == null) return NotFound();

            var dto = new
            {
                id = roleHd.Id,
                roleName = roleHd.RoleName,
                roleDetail_Dto = roleHd.UserRoleDts.Select(d => new {
                    idRole = d.Id,
                    idMenu = d.MenuId,
                    sortNumber = d.Menu.Sorting,
                    mainMenu = d.Menu.MainMenu,
                    itemMenu = d.Menu.ItemMenu,
                    isOpen = d.IsOpen,
                    isAdd = d.IsAdd,
                    isEdit = d.IsEdit,
                    isDelete = d.IsDelete
                })
            };

            return Ok(dto);
        }


        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] UserRoleHdDto dto)
        {
            var loginName = User.FindFirstValue(ClaimTypes.Name);

            // Validasi: RoleName wajib diisi
            if (string.IsNullOrWhiteSpace(dto.RoleName))
                return BadRequest(new { success = false, message = "Role Name is required" });

            // Validasi: RoleName tidak boleh duplikat
            var exists = await _context.UserRoleHds
                .AnyAsync(r => r.RoleName == dto.RoleName);
            if (exists)
                return Conflict(new { success = false, message = "Role Name already exists" });

            var roleHd = new UserRoleHd
            {
                Id = Guid.NewGuid(),
                RoleName = dto.RoleName,
                CreatedBy = loginName,
                CreatedDate = DateTime.Now,
            };

            _context.UserRoleHds.Add(roleHd);

            foreach (var detail in dto.RoleDetail_Dto ?? Enumerable.Empty<UserRoleDtDto>())
            {
                var roleDt = new UserRoleDt
                {
                    Id = Guid.NewGuid(),
                    HeaderId = roleHd.Id,
                    MenuId = detail.IdMenu,
                    IsOpen = detail.isOpen ?? false,
                    IsAdd = detail.isAdd ?? false,
                    IsEdit = detail.isEdit ?? false,
                    IsDelete = detail.isDelete ?? false,
                    CreatedBy = loginName,
                    CreatedDate = DateTime.Now
                };
                _context.UserRoleDts.Add(roleDt);
            }

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Role added successfully" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UserRoleHdDto dto)
        {
            var loginName = User.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrWhiteSpace(dto.RoleName))
                return BadRequest(new { success = false, message = "Role Name is required" });

            var roleHd = await _context.UserRoleHds.FindAsync(id);
            if (roleHd == null) return NotFound(new { success = false, message = "Role not found" });

            // Validasi: RoleName tidak boleh duplikat (kecuali dirinya sendiri)
            var exists = await _context.UserRoleHds
                .AnyAsync(r => r.RoleName == dto.RoleName && r.Id != id);
            if (exists)
                return Conflict(new { success = false, message = "Role Name already exists" });

            roleHd.RoleName = dto.RoleName;
            roleHd.ModifiedBy = loginName;
            roleHd.ModifiedDate = DateTime.Now;

            foreach (var detail in dto.RoleDetail_Dto ?? Enumerable.Empty<UserRoleDtDto>())
            {
                if (detail.IdRole != null && detail.IdRole != Guid.Empty)
                {
                    var existing = await _context.UserRoleDts.FindAsync(detail.IdRole);
                    if (existing != null)
                    {
                        existing.MenuId = detail.IdMenu;
                        existing.IsOpen = detail.isOpen ?? false;
                        existing.IsAdd = detail.isAdd ?? false;
                        existing.IsEdit = detail.isEdit ?? false;
                        existing.IsDelete = detail.isDelete ?? false;
                        existing.ModifiedBy = loginName;
                        existing.ModifiedDate = DateTime.Now;
                    }
                }
                else
                {
                    var roleDt = new UserRoleDt
                    {
                        Id = Guid.NewGuid(),
                        HeaderId = id,
                        MenuId = detail.IdMenu,
                        IsOpen = detail.isOpen ?? false,
                        IsAdd = detail.isAdd ?? false,
                        IsEdit = detail.isEdit ?? false,
                        IsDelete = detail.isDelete ?? false,
                        CreatedBy = loginName,
                        CreatedDate = DateTime.Now
                    };
                    _context.UserRoleDts.Add(roleDt);
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Role updated successfully" });
        }


        // DELETE: api/roles/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var roleHd = await _context.UserRoleHds
                .Include(r => r.UserRoleDts)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (roleHd == null)
                return NotFound(new { success = false, message = "Role not found" });

            // hapus semua detail
            _context.UserRoleDts.RemoveRange(roleHd.UserRoleDts);

            // hapus header
            _context.UserRoleHds.Remove(roleHd);

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Role deleted successfully" });
        }


        //[HttpDelete("{id}")]
        //public async Task<IActionResult> Delete(Guid id)
        //{
        //    var roleHd = await _context.UserRoleHds
        //        .Include(r => r.UserRoleDts)
        //        .FirstOrDefaultAsync(r => r.Id == id);

        //    if (roleHd == null) return NotFound();

        //    // hapus semua detail
        //    _context.UserRoleDts.RemoveRange(roleHd.UserRoleDts);

        //    // hapus header
        //    _context.UserRoleHds.Remove(roleHd);

        //    await _context.SaveChangesAsync();
        //    return Ok(new { message = "Role deleted permanently" });
        //}




        //// POST: api/roles/Add
        //[HttpPost("Add")]
        //public async Task<IActionResult> Add([FromBody] UserRoleHdDto dto)
        //{
        //    var loginName = User.FindFirstValue(ClaimTypes.Name);

        //    var roleHd = new UserRoleHd
        //    {
        //        Id = Guid.NewGuid(),
        //        RoleName = dto.RoleName,
        //        CreatedBy = loginName,
        //        CreatedDate = DateTime.Now,
        //    };

        //    _context.UserRoleHds.Add(roleHd);

        //    foreach (var detail in dto.RoleDetail_Dto)
        //    {
        //        var roleDt = new UserRoleDt
        //        {
        //            Id = Guid.NewGuid(),
        //            HeaderId = roleHd.Id,
        //            MenuId = detail.IdMenu,
        //            IsOpen = detail.isOpen ?? false,
        //            IsAdd = detail.isAdd ?? false,
        //            IsEdit = detail.isEdit ?? false,
        //            IsDelete = detail.isDelete ?? false
        //        };
        //        _context.UserRoleDts.Add(roleDt);
        //    }

        //    await _context.SaveChangesAsync();
        //    return Ok(roleHd);
        //}


        //[HttpPut("{id}")]
        //public async Task<IActionResult> Update(Guid id, [FromBody] UserRoleHdDto dto)
        //{
        //    var loginName = User.FindFirstValue(ClaimTypes.Name);

        //    var roleHd = await _context.UserRoleHds.FindAsync(id);
        //    if (roleHd == null) return NotFound();

        //    roleHd.RoleName = dto.RoleName;
        //    roleHd.ModifiedBy = loginName;
        //    roleHd.ModifiedDate = DateTime.Now;

        //    foreach (var detail in dto.RoleDetail_Dto ?? Enumerable.Empty<UserRoleDtDto>())
        //    {
        //        if (detail.IdRole != null && detail.IdRole != Guid.Empty)
        //        {
        //            // Update detail lama
        //            var existing = await _context.UserRoleDts.FindAsync(detail.IdRole);
        //            if (existing != null)
        //            {
        //                existing.MenuId = detail.IdMenu;
        //                existing.IsOpen = detail.isOpen ?? false;
        //                existing.IsAdd = detail.isAdd ?? false;
        //                existing.IsEdit = detail.isEdit ?? false;
        //                existing.IsDelete = detail.isDelete ?? false;
        //                existing.ModifiedBy = loginName;
        //                existing.ModifiedDate = DateTime.Now;
        //            }
        //        }
        //        else
        //        {
        //            // Tambah detail baru
        //            var roleDt = new UserRoleDt
        //            {
        //                Id = Guid.NewGuid(),
        //                HeaderId = id,
        //                MenuId = detail.IdMenu,
        //                IsOpen = detail.isOpen ?? false,
        //                IsAdd = detail.isAdd ?? false,
        //                IsEdit = detail.isEdit ?? false,
        //                IsDelete = detail.isDelete ?? false,
        //                CreatedBy = loginName,
        //                CreatedDate = DateTime.Now
        //            };
        //            _context.UserRoleDts.Add(roleDt);
        //        }
        //    }

        //    await _context.SaveChangesAsync();
        //    return Ok(roleHd);
        //}


        // DELETE: api/roles/{id}



        //// DELETE: api/roles/{id}
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> Delete(Guid id)
        //{
        //    var roleHd = await _context.UserRoleHds.FindAsync(id);
        //    if (roleHd == null) return NotFound();

        //    roleHd.IsDelete = true;
        //    _context.UserRoleHds.Update(roleHd);
        //    await _context.SaveChangesAsync();

        //    return Ok();
        //}


        //// PUT: api/roles/{id}
        //[HttpPut("{id}")]
        //public async Task<IActionResult> Update(Guid id, [FromBody] UserRoleHdDto dto)
        //{
        //    var loginName = User.FindFirstValue(ClaimTypes.Name);

        //    var roleHd = await _context.UserRoleHds.FindAsync(id);
        //    if (roleHd == null) return NotFound();

        //    roleHd.RoleName = dto.RoleName;
        //    roleHd.ModifiedBy = loginName;
        //    roleHd.ModifiedDate = DateTime.Now;

        //    _context.UserRoleHds.Update(roleHd);

        //    var oldDetails = _context.UserRoleDts.Where(d => d.HeaderId == id).ToListAsync();
        //    _context.UserRoleDts.RemoveRange(oldDetails);

        //    foreach (var detail in dto.RoleDetail_Dto)
        //    {
        //        var roleDt = new UserRoleDt
        //        {
        //            Id = Guid.NewGuid(),
        //            HeaderId = id,
        //            MenuId = detail.IdMenu,
        //            IsOpen = detail.isOpen ?? false,
        //            IsAdd = detail.isAdd ?? false,
        //            IsEdit = detail.isEdit ?? false,
        //            IsDelete = detail.isDelete ?? false
        //        };
        //        _context.UserRoleDts.Add(roleDt);
        //    }

        //    await _context.SaveChangesAsync();
        //    return Ok(roleHd);
        //}


    }
}
