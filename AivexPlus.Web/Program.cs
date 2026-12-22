using System.Text.Encodings.Web;
using System.Text.Unicode;
using System.Threading.RateLimiting;
using AivexPlus.Web.Data;
using AivexPlus.Web.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

var paths = new StoragePaths(Path.GetFullPath(builder.Configuration["Storage:Path"] ?? "App_Data", builder.Environment.ContentRootPath));
Directory.CreateDirectory(paths.Media);
Directory.CreateDirectory(paths.Keys);

services.AddSingleton(paths);
services.AddDbContext<AppDbContext>(o => o.UseSqlite($"Data Source={paths.Database}"));
// Keys on disk keep sign-ins and the encrypted mail password valid after a restart or a new release.
services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(paths.Keys)).SetApplicationName("AivexPlus");
services.AddSingleton<SiteContentStore>();
services.AddSingleton<Mailer>();
services.AddScoped<MediaStore>();
// Write Arabic as letters, not as &#x...; entities.
services.AddSingleton(HtmlEncoder.Create(UnicodeRanges.All));

services.AddIdentity<IdentityUser, IdentityRole>(o =>
{
    o.User.RequireUniqueEmail = true;
    o.Password.RequiredLength = 10;
    o.Password.RequireNonAlphanumeric = false;
    o.Password.RequireUppercase = false;
    o.Lockout.MaxFailedAccessAttempts = 5;
    o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();
services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.FromMinutes(1));
services.ConfigureApplicationCookie(o =>
{
    o.Cookie.Name = "aivex-admin";
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.LoginPath = "/admin/login";
    o.AccessDeniedPath = "/admin/login";
    o.ExpireTimeSpan = TimeSpan.FromDays(7);
});

services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("quote", http => RateLimitPartition.GetFixedWindowLimiter(
        http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new() { PermitLimit = 5, Window = TimeSpan.FromMinutes(10) }));
});
services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
services.AddRouting(o => o.LowercaseUrls = true);

var app = builder.Build();
await Seed.RunAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.Use((http, next) =>
{
    var h = http.Response.Headers;
    h.XContentTypeOptions = "nosniff";
    h.XFrameOptions = "SAMEORIGIN"; // the dashboard previews the site in a frame
    h["Referrer-Policy"] = "strict-origin-when-cross-origin";
    return next();
});
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(paths.Media),
    RequestPath = "/media",
    OnPrepareResponse = c =>
    {
        c.Context.Response.Headers.CacheControl = "public,max-age=31536000,immutable";
        // An uploaded SVG opened on its own must not be able to run scripts.
        c.Context.Response.Headers.ContentSecurityPolicy = "default-src 'none'; style-src 'unsafe-inline'; sandbox";
    },
});
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllers();
app.Run();
