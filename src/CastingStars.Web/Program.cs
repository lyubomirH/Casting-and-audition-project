using CastingStars.Data;
using CastingStars.Data.Entities;
using CastingStars.Services;
using CastingStars.Web.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;
using System.Text.Encodings.Web;
using System.Text.Unicode;

var builder = WebApplication.CreateBuilder(args);

// MVC + автоматична проверка на AntiForgery токен при всички POST заявки (защита от CSRF).
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// Razor Pages – нужни за готовите страници на ASP.NET Core Identity (/Identity/Account/...).
builder.Services.AddRazorPages();

// Кирилицата да се извежда като текст, а не като HTML entities (Razor пак енкодира опасните символи).
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

// База данни. Connection string-ът се пази в User Secrets (вж. docs/README.md).
// "Database:UseInMemory" = true стартира приложението без SQL Server (за бърза демонстрация).
var useInMemory = builder.Configuration.GetValue<bool>("Database:UseInMemory");
builder.Services.AddDbContext<CastingStarsDbContext>(options =>
{
    if (useInMemory)
        options.UseInMemoryDatabase("CastingStarsDemo");
    else
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// ASP.NET Core Identity с готовия потребителски интерфейс (вход, регистрация, управление на акаунта).
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 6;
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddRoles<IdentityRole>()
    .AddUserManager<CastingStarsUserManager>()
    .AddEntityFrameworkStores<CastingStarsDbContext>();

// Бисквитката за вход: HttpOnly, SameSite, Secure при HTTPS.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    options.Cookie.Name = "CastingStars.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// При смяна на роля от администратора бисквитката на потребителя се опреснява до минута.
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.FromMinutes(1));

// Бизнес слой (CastingStars.Services).
builder.Services.AddCastingStarsServices();

var app = builder.Build();

// Схемата и началните данни (папка Seed) идват от миграциите в CastingStars.Data.
if (app.Environment.IsDevelopment() || useInMemory)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<CastingStarsDbContext>();
    if (useInMemory)
        await db.Database.EnsureCreatedAsync();
    else
        await db.Database.MigrateAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Персонализирани страници за 404, 403 и др.
app.UseStatusCodePagesWithReExecute("/Home/StatusCode/{0}");

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();

/// <summary>Нужен за интеграционни тестове (WebApplicationFactory).</summary>
public partial class Program { }
