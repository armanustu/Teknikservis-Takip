//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using YerindeTeknikServis.Data;
//using YerindeTeknikServis.Models;
//using Microsoft.AspNetCore.Identity.UI.Services;
//// EmailSender için
//using System;

//var builder = WebApplication.CreateBuilder(args);

//// Database bağlantısı
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddDatabaseDeveloperPageExceptionFilter();

//// Identity ayarları
//builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
//{
//    // Şifre kuralları
//    options.Password.RequireDigit = true;
//    options.Password.RequireLowercase = true;
//    options.Password.RequireUppercase = true;
//    options.Password.RequireNonAlphanumeric = true;
//    options.Password.RequiredLength = 6;

//    // Kullanıcı kuralları
//    options.User.RequireUniqueEmail = false;
//    options.SignIn.RequireConfirmedEmail = false;
//})
//.AddEntityFrameworkStores<ApplicationDbContext>()
//.AddDefaultTokenProviders();

//// Cookie ayarları
//builder.Services.ConfigureApplicationCookie(options =>
//{
//    options.LoginPath = "/Identity/Account/Login";
//    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
//    options.ExpireTimeSpan = TimeSpan.FromDays(30);
//    options.SlidingExpiration = true;
//});

//// E-posta gönderici servisi
//builder.Services.AddTransient<IEmailSender, EmailSender>();

//// Antiforgery ayarları
//builder.Services.AddAntiforgery(options =>
//{
//    options.HeaderName = "RequestVerificationToken";
//});

//// MVC ve Razor Pages
//builder.Services.AddControllersWithViews();
//builder.Services.AddRazorPages();

//var app = builder.Build();

//// Middleware pipeline
//if (app.Environment.IsDevelopment())
//{
//    app.UseDeveloperExceptionPage();
//    app.UseMigrationsEndPoint();
//}
//else
//{
//    app.UseExceptionHandler("/Home/Error");
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{area=Admin}/{controller=Musteri}/{action=YeniMusteri}/{id?}");
//app.MapRazorPages();

//// Admin kullanıcı ve rollerini oluştur
//using (var scope = app.Services.CreateScope())
//{
//    var services = scope.ServiceProvider;
//    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
//    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
//    await SeedDatabase(userManager, roleManager);
//}

//app.Run();

//// Seed işlemi
//static async Task SeedDatabase(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
//{
//    string[] roleNames = { "Admin", "Muhasebe", "Teknisyen", "YetkiliPersonel", "Moderator" };

//    foreach (var roleName in roleNames)
//    {
//        if (!await roleManager.RoleExistsAsync(roleName))
//        {
//            await roleManager.CreateAsync(new IdentityRole(roleName));
//        }
//    }

//    var adminUser = await userManager.FindByNameAsync("admin");//Bu kod veri tabanında admin diye bir kullancı yoksa veritabanı user tablosuna admin bilgilerini ekler
//    if (adminUser == null)
//    {
//        adminUser = new ApplicationUser
//        {
//            UserName = "admin",
//            Name = "Uğur",
//            Surname = "Bayrak",
//            Email = "admin@example.com",
//            Role = "Admin",
//            EmailConfirmed = true
//        };

//        var result = await userManager.CreateAsync(adminUser, "Admin123!");
//        if (result.Succeeded)
//        {
//            await userManager.AddToRoleAsync(adminUser, "Admin");
//        }
//    }
//}


using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using YerindeTeknikServis.Data;
using YerindeTeknikServis.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Database bağlantısı
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), sqlOptions =>
    {
        // Türkçe karakter desteği veya SplitQuery gibi opsiyonlar burada
        sqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
    }));


builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Identity ayarları ve yapılandırılması
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = false;
    options.SignIn.RequireConfirmedEmail = false;

    // Kullanıcı gereksinimleri - Türkçe karakter desteği
    options.User.AllowedUserNameCharacters =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+çğıöşüÇĞIİÖŞÜ";
    options.User.RequireUniqueEmail = true;

    // Hesap kilitleme
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // E-posta onay gereksinimleri

    options.SignIn.RequireConfirmedPhoneNumber = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI();

// Kültür ayarları - Türkçe desteği
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { "tr-TR", "en-US" };
    options.SetDefaultCulture("tr-TR")
           .AddSupportedCultures(supportedCultures)
           .AddSupportedUICultures(supportedCultures);
});



builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.SlidingExpiration = true;
});

builder.Services.AddTransient<IEmailSender, EmailSender>();
//toen yapılandırılmasını sağlar
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
});


//gelen token doğruluğunu kontrol eder

//builder.Services.AddRazorPages() bu kod satırı sadece antiforgery token  kullanılan yerde sayfanın çalışıması çalışılacakır aksi takdir bu kod satırını kullanırsan antiforgery token olmayan yerde sayfa kodları çalışmıyacaktır
//        .AddMvcOptions(options =>
//        {
//            // Tüm POST isteklerinde otomatik antiforgery doğrulaması yapar.
//            options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
//        });

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area=Admin}/{controller=Musteri}/{action=YeniMusteri}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Burada admin kullanıcı ve rol oluşturma işlemini yapıyoruz
await CreateAdminUserAsync(app.Services);

app.Run();

static async Task CreateAdminUserAsync(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var serviceProvider = scope.ServiceProvider;

    var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string adminEmail = "admin@example.com";
    string password = "Admin123!";
    string roleName = "Admin";

    // Rolü oluştur
    if (!await roleManager.RoleExistsAsync(roleName))
    {
        await roleManager.CreateAsync(new IdentityRole(roleName));
    }

    // Admin kullanıcısı oluştur
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = "admin",
            Email = adminEmail,
            EmailConfirmed = true,
            Name = "Sistem",
            Surname = "Yöneticisi",
            Role = roleName
        };

        var result = await userManager.CreateAsync(adminUser, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, roleName);
        }
    }
}





