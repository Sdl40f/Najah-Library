using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using SmartAdmin.Data;
using SmartAdmin.Data.Seeds;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Repositories.Implementations;
using SmartAdmin.Repositories.Interfaces;
using SmartAdmin.Services.Implementations;
using SmartAdmin.Services.Interfaces;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/smartadmin-.log", rollingInterval: RollingInterval.Day)
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // ── Serilog ──
    builder.Host.UseSerilog((ctx, lc) => lc.ReadFrom.Configuration(ctx.Configuration));

    // ── Database ──
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
            sql => sql.EnableRetryOnFailure()));

    // ── Identity ──
    builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedEmail = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

    // ── Cookie ──
    builder.Services.ConfigureApplicationCookie(options =>
    {
        options.LoginPath = "/account/login";
        options.LogoutPath = "/account/logout";
        options.AccessDeniedPath = "/account/access-denied";
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

    // ── MVC ──
    var mvcBuilder = builder.Services.AddControllersWithViews(options =>
    {
        options.Filters.Add<Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute>();
    });
    if (builder.Environment.IsDevelopment())
        mvcBuilder.AddRazorRuntimeCompilation();
    builder.Services.Configure<Microsoft.AspNetCore.Mvc.Razor.RazorViewEngineOptions>(o =>
    {
        o.ViewLocationFormats.Add("/Views/Admin/{1}/{0}.cshtml");
    });
    builder.Services.AddResponseCompression(opts => opts.EnableForHttps = true);
    builder.Services.AddResponseCaching();
    builder.Services.AddMemoryCache();
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddDistributedMemoryCache();
    builder.Services.AddSession(o =>
    {
        o.IdleTimeout = TimeSpan.FromHours(2);
        o.Cookie.HttpOnly = true;
        o.Cookie.IsEssential = true;
        o.Cookie.Name = ".SmartAdmin.Cart";
    });

    // ── Repositories ──
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

    // ── Services ──
    builder.Services.AddScoped<IDashboardService, DashboardService>();
    builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();
    builder.Services.AddScoped<INotificationService, NotificationService>();
    builder.Services.AddScoped<IAppointmentService, AppointmentService>();
    builder.Services.AddScoped<ICartService, CartService>();

    // ── HSTS & Compression ──
    builder.Services.AddHsts(options =>
    {
        options.Preload = true;
        options.IncludeSubDomains = true;
        options.MaxAge = TimeSpan.FromDays(365);
    });

    var app = builder.Build();

    // ── Database Migration & Seeding ──
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            await db.Database.MigrateAsync();
            await DataSeeder.SeedAsync(db, userManager, roleManager);
            logger.LogInformation("قاعدة البيانات جاهزة ✓");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "خطأ في تهيئة قاعدة البيانات");
        }
    }

    // ── Pipeline ──
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/home/error");
        app.UseHsts();
    }
    else
    {
        app.UseDeveloperExceptionPage();
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseResponseCompression();
    app.UseResponseCaching();
    app.UseRouting();
    app.UseSession();
    app.UseAuthentication();
    app.UseAuthorization();

    // ── Routes ──
    app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

    Log.Information("Najah Library يعمل على المنفذ {Urls}", string.Join(", ", app.Urls));
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "فشل تشغيل Najah Library");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
