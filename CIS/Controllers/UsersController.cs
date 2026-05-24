using CIS.DTO;
using CIS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace CIS.Controllers
{
    [Authorize]
    // expose both MVC view route and API route
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : Controller
    {
        private readonly appContext _context;

        public UsersController(appContext context)
        {
            _context = context;
        }

        // view: GET /users
        public IActionResult Index()
        {
            var userRole = User.FindFirstValue("User Setting");
            if (userRole == "True")
            {
                return View();
            }
            return RedirectToAction("Error", "Home");
        }

        [HttpGet("GetList")]
        public async Task<IActionResult> GetList()  //load table
        {
            var users = await _context.Users
                .Where(u => u.IsDelete == null || u.IsDelete == false)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    DisplayName = u.DisplayName,
                    UserMail = u.Mail,
                    DeptId = u.DeptId,
                    IdRoleHd = u.IdRoleHd,
                    DeptName = u.Dept.DeptName,
                    RoleName = u.IdRoleHdNavigation.RoleName,
                    IsStatus = u.IsStatus ?? false, // false=Local, true=Domain
                    CreatedBy = u.CreatedBy,
                    CreatedDate = u.CreatedDate,
                    ModifiedBy = u.ModifiedBy,
                    ModifiedDate = u.ModifiedDate
                })
                .ToListAsync();

            return Ok(users);
            //return Ok(new { data = users });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var oData = new AppData.BaseClass();
            var user = await _context.Users
                .Where(u => u.Id == id && (u.IsDelete == null || u.IsDelete == false))
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    DisplayName = u.DisplayName,
                    UserMail = u.Mail,
                    DeptId = u.DeptId,
                    IdRoleHd = u.IdRoleHd,
                    DeptName = u.Dept.DeptName,
                    RoleName = u.IdRoleHdNavigation.RoleName,
                    IsStatus = u.IsStatus ?? false, // false=Local, true=Domain
                    Pwd = u.IsStatus == false ? oData.PasswordDecrypt(u.Pwd) : null,
                    CreatedBy = u.CreatedBy,
                    CreatedDate = u.CreatedDate,
                    ModifiedBy = u.ModifiedBy,
                    ModifiedDate = u.ModifiedDate
                })
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound(new { success = false, message = "User not found" });

            return Ok(user);
        }


        // ADD NEW USER
        //[HttpPost("Add")]
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] UserDto dto)
        {
            var loginName = User.FindFirstValue(ClaimTypes.Name);
            var oData = new AppData.BaseClass();


            // Validasi: jika Local user, password wajib
            //if (!dto.IsStatus && string.IsNullOrWhiteSpace(dto.Pwd))
            //    return BadRequest(new { success = false, message = "Password required for Local user" });

            var user = new User
            {
                Id = Guid.NewGuid(),
                UserName = dto.UserName,
                DisplayName = dto.DisplayName,
                Mail = dto.UserMail,
                Pwd = dto.IsStatus ? null : oData.PasswordEncript(dto.Pwd), // Domain user tidak perlu password
                DeptId = dto.DeptId,
                IdRoleHd = dto.IdRoleHd,
                IsStatus = dto.IsStatus, // true=Domain, false=Local
                CreatedBy = loginName,
                CreatedDate = DateTime.Now,
                IsDelete = false
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "User added successfully" });
        }


        // UPDATE USER
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UserDto dto)
        {
            var oData = new AppData.BaseClass();

            var loginName = User.FindFirstValue(ClaimTypes.Name);

            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { success = false, message = "User not found" });

            // Validasi: jika Local user, password wajib
            //if (!dto.IsStatus && string.IsNullOrWhiteSpace(dto.Pwd))
            //    return BadRequest(new { success = false, message = "Password required for Local user" });

            user.UserName = dto.UserName;
            user.DisplayName = dto.DisplayName;
            user.Mail = dto.UserMail;
            user.DeptId = dto.DeptId;
            user.IdRoleHd = dto.IdRoleHd;
            user.IsStatus = dto.IsStatus;

            // Update password hanya untuk Local user
            if (!dto.IsStatus && !string.IsNullOrWhiteSpace(dto.Pwd))
                user.Pwd = oData.PasswordEncript(dto.Pwd);

            user.ModifiedBy = loginName;
            user.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "User updated successfully" });
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { success = false, message = "User not found" });

            // Soft delete (jika pakai IsDelete flag)
            user.IsDelete = true;
            user.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "User deleted successfully" });
        }



        //// GET: api/users
        //[HttpGet("GetAll")]
        //public async Task<IActionResult> GetAll()
        //{
        //    var users = await _context.Users
        //        .Where(u => u.IsDelete == false)
        //        .Select(u => new UserDto
        //        {
        //            Id = u.Id,
        //            UserName = u.UserName,
        //            DisplayName = u.DisplayName,
        //            UserMail = u.Mail,
        //            DeptId = u.DeptId,
        //            DeptName = _context.Departments
        //                               .Where(d => d.Id == u.DeptId)
        //                               .Select(d => d.DeptName)
        //                               .FirstOrDefault(),
        //            IdRoleHd = u.IdRoleHd,
        //            RoleGroupName = _context.UserRoleHds
        //                                    .Where(r => r.Id == u.IdRoleHd)
        //                                    .Select(r => r.RoleName)
        //                                    .FirstOrDefault(),
        //            CreatedBy = u.CreatedBy,
        //            CreatedDate = u.CreatedDate,
        //            ModifiedBy = u.ModifiedBy,
        //            ModifiedDate = u.ModifiedDate
        //        })
        //        .ToListAsync();

        //    return Ok(new { data = users }); // cocok dengan DataTables
        //}

        // POST: api/users

        //[HttpPost]
        //public async Task<IActionResult> Add([FromBody] UserDto dto)
        //{
        //    var user = new User
        //    {
        //        Id = Guid.NewGuid(),
        //        UserName = dto.UserName,
        //        DisplayName = dto.DisplayName,
        //        Mail = dto.UserMail,
        //        DeptId = dto.DeptId,
        //        IdRoleHd = dto.IdRoleHd,
        //        CreatedBy = dto.CreatedBy ?? "system",
        //        CreatedDate = DateTime.Now,
        //        IsDelete = false
        //    };

        //    _context.Users.Add(user);
        //    await _context.SaveChangesAsync();
        //    return Ok(user);
        //}


        //// PUT: api/users/{id}
        //[HttpPut("{id}")]
        //public async Task<IActionResult> Update(Guid id, [FromBody] UserDto dto)
        //{
        //    var user = await _context.Users.FindAsync(id);
        //    if (user == null) return NotFound();

        //    user.UserName = dto.UserName;
        //    user.DisplayName = dto.DisplayName;
        //    user.Mail = dto.UserMail;
        //    user.DeptId = dto.DeptId;
        //    user.IdRoleHd = dto.IdRoleHd;
        //    user.ModifiedBy = dto.ModifiedBy ?? "system";
        //    user.ModifiedDate = DateTime.Now;

        //    _context.Users.Update(user);
        //    await _context.SaveChangesAsync();
        //    return Ok(user);
        //}

        // DELETE: api/users/{id}


        //private readonly ILogger<UsersController> _logger;

        //public UsersController(ILogger<UsersController> logger)
        //{
        //    _logger = logger;
        //}

        //private static readonly List<UserDto> _users = new();
        //private static readonly object _lock = new();


        //private static List<UserDto> _users = new List<UserDto>();

        //[HttpGet("GetAll")]
        //public IActionResult GetAll()
        //{
        //    return Ok(new { data = _users });
        //    //return Ok(_users);
        //}


        //[HttpGet("/api/users/GetListAsync")]
        //public async Task<List<UserDto>> GetListAsync()
        //{
        //    var _context = new appContext();

        //    var dataDto = await _context.Users.Include(i => i.IdRoleHdNavigation).Select(i => new UserDto()  //dari tabel user dimasukkan ke UsersDto
        //    {
        //        Id = i.Id,
        //        UserName = i.UserName,
        //        DisplayName = i.DisplayName,
        //        //DeptName = 
        //        RoleGroupName = i.IdRoleHdNavigation.RoleName,
        //        CreatedBy = i.CreatedBy,
        //        CreatedDate = i.CreatedDate,
        //        //ModifiedBy = i.ModifiedBy,
        //        //ModifiedDate = i.ModifiedDate,

        //    }).ToListAsync();

        //    return dataDto;

        //}


        //// Simple in-memory store for demo purposes. Replace with DB in production.
        //private static readonly List<UserDto> _users = new();
        //private static readonly object _lock = new();

        //// API: GET api/users/GetAll
        //[HttpGet("GetAll")]
        //public ActionResult<IEnumerable<UserDto>> GetAll()
        //{
        //    var list = _users.OrderBy(u => u.UserName).ToList();
        //    return Ok(new { data = list });
        //    //return Ok(list);
        //}

        //// API: GET api/users/{id}
        //[HttpGet("{id}")]
        //public ActionResult<UserDto> Get(Guid id)
        //{
        //    var user = _users.FirstOrDefault(u => u.Id == id);
        //    if (user == null) return NotFound();
        //    return Ok(user);
        //}

        //// API: POST api/users
        //[HttpPost]
        //public ActionResult<UserDto> Create([FromBody] UserDto dto)
        //{
        //    if (dto == null)
        //    {
        //        return BadRequest();
        //    }

        //    dto.Id = Guid.NewGuid();
        //    dto.CreatedBy = User?.Identity?.Name ?? dto.CreatedBy ?? "system";
        //    dto.CreatedDate = DateTime.UtcNow;

        //    lock (_lock)
        //    {
        //        _users.Add(dto);
        //    }

        //    _logger.LogInformation("User created: {UserName} ({Id})", dto.UserName, dto.Id);

        //    return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        //}

        //// API: PUT api/users/{id}
        //[HttpPut("{id}")]
        //public IActionResult Update(Guid id, [FromBody] UserDto dto)
        //{
        //    if (dto == null || id == Guid.Empty)
        //    {
        //        return BadRequest();
        //    }

        //    lock (_lock)
        //    {
        //        var existing = _users.FirstOrDefault(u => u.Id == id);
        //        if (existing == null) return NotFound();

        //        existing.UserName = dto.UserName;
        //        existing.DisplayName = dto.DisplayName;
        //        existing.UserMail = dto.UserMail;
        //        //existing.SiteName = dto.SiteName;
        //        existing.DeptName = dto.DeptName;
        //        existing.RoleGroupName = dto.RoleGroupName;
        //        existing.ModifiedBy = User?.Identity?.Name ?? dto.ModifiedBy ?? "system";
        //        existing.ModifiedDate = DateTime.UtcNow;
        //    }

        //    _logger.LogInformation("User updated: {UserId}", id);

        //    return NoContent();
        //}

        //// API: DELETE api/users/{id}
        //[HttpDelete("{id}")]
        //public IActionResult Delete(Guid id)
        //{
        //    lock (_lock)
        //    {
        //        var existing = _users.FirstOrDefault(u => u.Id == id);
        //        if (existing == null) return NotFound();
        //        _users.Remove(existing);
        //    }

        //    _logger.LogInformation("User deleted: {UserId}", id);

        //    return NoContent();
        //}
    }
}
