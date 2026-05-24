using CIS.Models;
using CIS.DTO;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Novell.Directory.Ldap;
using System.Security.Claims;

namespace CIS.Controllers
{
    public class AuthController : Controller
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            try
            {
                // Clear the existing external cookie
                await HttpContext.SignOutAsync(
                    "CisCookieSchema");

                return RedirectToAction("Index", "Home");

            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpPost("/api/auth/authorize")]
        public async Task<string> Authorize(AuthDto arg)
        {
            try
            {
                //var builder = WebApplication.CreateBuilder();  //jangan pake ini - ganti jadi pakai private readonly IConfiguration _configuration;

                //var checkRequest = BeginRequest();
                //if (checkRequest == 1)
                //{

                var oData = new AppData.BaseClass();

                var _context = new appContext();


                var UserDB = await _context.Users.FirstOrDefaultAsync(i => i.UserName == arg.UserName);
                if (UserDB == null)  //jika user tidak ada maka 
                {
                    return "Sorry, User Name is invalid";
                }

                else //jika user nya ada
                {

                    if (UserDB.IsStatus == false)  //jika usernya local bukan domain
                    {
                        if (arg.Pswd == null)
                        {
                            return "Sorry, Password is incorrect";
                        }

                        string PassDtoEnc = oData.PasswordEncript(arg.Pswd);

                        //if (PassDtoEnc.ToLower() != UserDB.Pwd.ToLower())  //jika paswordnya setelah di encrypt lalu di bandingkan dengan yang ada di DB tidak sama maka
                        if (PassDtoEnc != UserDB.Pwd)
                        {
                            return "Sorry, Password is incorrect";
                        }
                        else //jika passwordnya benar
                        {
                            var claims = new List<Claim> //untuk membawa atribut dari user yang login (misalnya role nya dan Id user) diperlukan untuk validasi tombol pada setiap menu
                            {
                                new Claim(ClaimTypes.NameIdentifier,UserDB.Id.ToString()),
                                new Claim(ClaimTypes.GivenName,UserDB.DisplayName.ToString()),
                                new Claim(ClaimTypes.Name,UserDB.UserName.ToString()),
                                new Claim(ClaimTypes.Role,UserDB.IdRoleHd.ToString()),

                                //new Claim(ClaimTypes.Name, user.Email),
                                //new Claim("FullName", user.FullName),
                                //new Claim(ClaimTypes.Role, "Administrator"),
                            };

                            var RoleDB = await _context.UserRoleDts.Include(i => i.Menu).Where(i => i.HeaderId == UserDB.IdRoleHd).ToListAsync();

                            foreach (var item in RoleDB)
                            {
                                claims.Add(new Claim(item.Menu.ItemMenu.ToString(), item.IsOpen.ToString()));
                                claims.Add(new Claim(item.Menu.ItemMenu.ToString(), item.IsAdd.ToString()));
                                claims.Add(new Claim(item.Menu.ItemMenu.ToString(), item.IsEdit.ToString()));
                                claims.Add(new Claim(item.Menu.ItemMenu.ToString(), item.IsDelete.ToString()));
                            }


                            var claimsIdentity = new ClaimsIdentity(
                                claims, "CisCookieSchema");

                            var authProperties = new AuthenticationProperties
                            {
                                //AllowRefresh = <bool>,
                                // Refreshing the authentication session should be allowed.

                                //ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(10),
                                // The time at which the authentication ticket expires. A 
                                // value set here overrides the ExpireTimeSpan option of 
                                // CookieAuthenticationOptions set with AddCookie.

                                //IsPersistent = true,
                                // Whether the authentication session is persisted across 
                                // multiple requests. When used with cookies, controls
                                // whether the cookie's lifetime is absolute (matching the
                                // lifetime of the authentication ticket) or session-based.

                                //IssuedUtc = <DateTimeOffset>,
                                // The time at which the authentication ticket was issued.

                                //RedirectUri = <string>
                                // The full path or absolute URI to be used as an http 
                                // redirect response value.
                            };

                            await HttpContext.SignInAsync(
                                "CisCookieSchema",
                                new ClaimsPrincipal(claimsIdentity),
                                authProperties);


                            return "1";
                        }
                    }
                    else  //jika usernya domain
                    {
                        string ldapserver = _configuration["LDAP:LDAPSvr"];   //_configuration.GetValue<string>("LDAPSvr");     //builder.Configuration.GetValue<string>("LDAPSvr");
                        string ldapport = _configuration["LDAP:LDAPPort"];   //_configuration.GetValue<int>("LDAPPort");     //builder.Configuration.GetValue<int>("LDAPPort");
                        string ldapDomain = _configuration["LDAP:LDAPDomain"];     //builder.Configuration.GetValue<string>("LDAPDomain");


                        try
                        {
                            //directory LDAP just can use Novell.Directory.Ldap. the another schema cannot
                            LdapConnection ldapConn = new LdapConnection();
                            await ldapConn.ConnectAsync(ldapserver, Convert.ToInt32(ldapport));

                            //ldapConn.BindAsync($"globalnet\\{arg.UserName}", arg.Pswd);
                            await ldapConn.BindAsync(ldapDomain + arg.UserName, arg.Pswd);
                            //ldapConn.Disconnect();


                            var claims = new List<Claim>  //untuk membawa atribut dari user yang login (misalnya role nya dan Id user) diperlukan untuk validasi tombol pada setiap menu
                            {
                                new Claim(ClaimTypes.NameIdentifier,UserDB.Id.ToString()),
                                new Claim(ClaimTypes.GivenName,UserDB.DisplayName.ToString()),
                                new Claim(ClaimTypes.Name,UserDB.UserName.ToString()),
                                new Claim(ClaimTypes.Role,UserDB.IdRoleHd.ToString()),
                            //new Claim("FullName", user.FullName),
                            //new Claim(ClaimTypes.Role, "Administrator"),
                            };

                            var RoleDB = await _context.UserRoleDts.Include(i => i.Menu).Where(i => i.IsOpen == true && i.HeaderId == UserDB.IdRoleHd).ToListAsync();

                            foreach (var item in RoleDB)
                            {
                                claims.Add(new Claim(item.Menu.ItemMenu.ToString(), item.IsOpen.ToString()));
                                claims.Add(new Claim(item.Menu.ItemMenu.ToString(), item.IsAdd.ToString()));
                                claims.Add(new Claim(item.Menu.ItemMenu.ToString(), item.IsEdit.ToString()));
                                claims.Add(new Claim(item.Menu.ItemMenu.ToString(), item.IsDelete.ToString()));
                            }


                            var claimsIdentity = new ClaimsIdentity(
                                claims, "CisCookieSchema");

                            var authProperties = new AuthenticationProperties
                            {
                                //AllowRefresh = <bool>,
                                // Refreshing the authentication session should be allowed.

                                //ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(10),
                                // The time at which the authentication ticket expires. A 
                                // value set here overrides the ExpireTimeSpan option of 
                                // CookieAuthenticationOptions set with AddCookie.

                                //IsPersistent = true,
                                // Whether the authentication session is persisted across 
                                // multiple requests. When used with cookies, controls
                                // whether the cookie's lifetime is absolute (matching the
                                // lifetime of the authentication ticket) or session-based.

                                //IssuedUtc = <DateTimeOffset>,
                                // The time at which the authentication ticket was issued.

                                //RedirectUri = <string>
                                // The full path or absolute URI to be used as an http 
                                // redirect response value.
                            };

                            await HttpContext.SignInAsync(
                                "CisCookieSchema",
                                new ClaimsPrincipal(claimsIdentity),
                                authProperties);


                            return "1";
                        }
                        catch (LdapException ex)
                        {

                            return $"{ex.Message}: Please check your username or password";   //arg.Pswd "Error authenticating to server, please check your username or password";
                        }

                    }

                }

            }
            catch (Exception)
            {

                throw;
            }
        }


    }
}
