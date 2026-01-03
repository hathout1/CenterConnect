using CenterConnect.Data;
using CenterConnect.Data.Repositories.Implementation;
using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Models.Entities;
using CenterConnect.Services.Implementation;
using CenterConnect.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // ==================== DATABASE ====================
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        // ==================== IDENTITY ====================
        builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
        {
            options.SignIn.RequireConfirmedAccount = false;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>();

        // ==================== SERILOG ====================
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .CreateLogger();

        builder.Host.UseSerilog();

        // ==================== COOKIES ====================
        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.LogoutPath = "/Account/Logout";
            options.AccessDeniedPath = "/Account/AccessDenied";
            options.ExpireTimeSpan = TimeSpan.FromHours(24);
            options.SlidingExpiration = true;
        });

        // ==================== REPOSITORIES & SERVICES ====================
        builder.Services.AddScoped<IUnitOfWork>(serviceProvider =>
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            return new UnitOfWork(context);
        });

        builder.Services.AddScoped<IAdminService, AdminService>();
        builder.Services.AddScoped<IInstructorService, InstructorService>();
        builder.Services.AddScoped<IStudentService, StudentService>();
        builder.Services.AddScoped<IEmailService, EmailService>();
        // ==================== MVC WITH CUSTOM VIEW LOCATIONS ====================
        builder.Services.AddControllersWithViews()
            .AddRazorOptions(options =>
            {
                options.ViewLocationFormats.Clear();
                options.ViewLocationFormats.Add("/Views/Admin/{1}/{0}.cshtml");
                options.ViewLocationFormats.Add("/Views/Instructor/{1}/{0}.cshtml");
                options.ViewLocationFormats.Add("/Views/Student/{1}/{0}.cshtml");
                options.ViewLocationFormats.Add("/Views/{1}/{0}.cshtml");
                options.ViewLocationFormats.Add("/Views/Shared/{0}.cshtml");
                options.ViewLocationFormats.Add("/Pages/Shared/{0}.cshtml");
            });

        builder.Services.AddRazorPages();

        // ==================== HEALTH CHECKS ====================
        // Option 1: With EF Core health check (requires package)
        builder.Services.AddHealthChecks()
            .AddDbContextCheck<ApplicationDbContext>();

        // Option 2: Simple health check (no package needed) - Use if above doesn't work
        // builder.Services.AddHealthChecks();

        var app = builder.Build();

        // ==================== DATABASE SEEDING ====================
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;

            try
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                var logger = services.GetRequiredService<ILogger<Program>>();

                logger.LogInformation("Starting database migration...");
                await context.Database.MigrateAsync();
                logger.LogInformation("Database migration completed.");

                logger.LogInformation("Starting database seeding...");
                var seeder = new DatabaseSeeder(context, userManager, roleManager);
                await seeder.SeedAsync();
                logger.LogInformation("Database seeding completed successfully.");
            }
            catch (Exception ex)
            {
                var logger = services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "An error occurred while seeding the database.");

                // In production, you might want to rethrow:
                // throw;
            }
        }

        // ==================== HTTP PIPELINE ====================
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseMigrationsEndPoint();
        }
        else
        {
            // Production error handling
            app.UseExceptionHandler("/Error");
            app.UseStatusCodePagesWithReExecute("/Error/{0}");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        // ==================== HEALTH CHECK ENDPOINT ====================
        app.MapHealthChecks("/health");

        // ==================== ROUTES ====================
        app.MapControllerRoute(
            name: "admin-dashboard",
            pattern: "Dashboard/Admin",
            defaults: new { controller = "AdminDashboard", action = "Index" });

        app.MapControllerRoute(
            name: "instructor-dashboard",
            pattern: "Dashboard/Instructor",
            defaults: new { controller = "InstructorDashboard", action = "Index" });

        app.MapControllerRoute(
            name: "student-dashboard",
            pattern: "Dashboard/Student",
            defaults: new { controller = "StudentDashboard", action = "Index" });

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Account}/{action=Login}/{id?}");

        app.MapRazorPages();

        Log.Information("Application starting...");
        app.Run();
    }
}