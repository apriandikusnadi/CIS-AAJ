using Microsoft.EntityFrameworkCore;
using CIS.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<appContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ApplicationDB")));

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

// Authentication & Cookie setup
builder.Services.AddAuthentication("CisCookieSchema")
    .AddCookie("CisCookieSchema", options =>
    {
        options.Cookie.Name = "CisCookie";  // nama cookie
        options.LoginPath = "/auth/login";  // halaman login default
        //options.AccessDeniedPath = "/auth/denied"; // halaman akses ditolak

        options.SlidingExpiration = true;

        var SignOutExp = builder.Configuration.GetValue<int>("SignOutTimeExp");  //ini pastikan ada di appsettings.json, misal: "SignOutTimeExp": 30

        options.ExpireTimeSpan = TimeSpan.FromMinutes(SignOutExp);

        // penting untuk AJAX login agar cookie terbaca di browser
        options.Cookie.SameSite = SameSiteMode.None;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.HttpOnly = true;
    });

//builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();   // harus sebelum UseAuthorization
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();





//using Microsoft.EntityFrameworkCore;
//using CIS.Models;


//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddDbContext<appContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("ApplicationDB")));


//// Add services to the container.
//builder.Services.AddRazorPages();

//builder.Services.AddControllersWithViews();

//builder.Services.AddAuthentication("CisCookieSchema")
//    .AddCookie("CisCookieSchema", options =>
//    {
//        options.Cookie.Name = "CisCookie";  //usahakan pakai ini utk menghindari masalah restart Application Pool di IIS

//        options.LoginPath = "/auth/login";

//        options.SlidingExpiration = true;  // Refresh cookie on each request if within the expiration time

//        var SignOutExp = builder.Configuration.GetValue<int>("SignOutTimeExp");
//        options.ExpireTimeSpan = TimeSpan.FromMinutes(SignOutExp);  //Give Expired Login value



//    });

//builder.Services.AddAuthorization();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

//app.Run();
