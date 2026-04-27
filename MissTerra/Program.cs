using Hangfire;
using Hangfire.Dashboard;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MissTerra.Data;
using MissTerra.Services;
using Microsoft.Extensions.Options;
using MissTerra.Hubs;                   
using MissTerra.Services;

var builder = WebApplication.CreateBuilder(args);
// Add SendGrid Service
builder.Services.AddScoped<ISendGridService, SendGridService>();
builder.Services.AddScoped<NewsletterService>();
// Add services to the container.
builder.Services.AddControllersWithViews();

// ✅ Session Configuration              
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(7);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// ✅ Database Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ✅ Identity Configuration with Security
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // Password settings - Strong for security
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// ✅ Cookie Configuration
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(1);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});

// ============================================
// EMAIL & NOTIFICATION SERVICES
// ============================================

// Email service
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<IEmailService, EmailService>();

// Real-time notification service
builder.Services.AddScoped<RealTimeNotificationService>();

// SignalR for real-time updates
builder.Services.AddSignalR();

// Hangfire for background jobs
builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();

// Newsletter service
builder.Services.AddScoped<NewsletterService>();

// Existing notification service
builder.Services.AddScoped<NotificationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/ClientHome/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// ============================================
// ROUTES
// ============================================

// Area Route - for Admin
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// Default Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ClientHome}/{action=Index}/{id?}");

// Diagnostic Route
app.MapControllerRoute(
    name: "diagnostic",
    pattern: "diagnostic/{action=Index}/{id?}",
    defaults: new { controller = "Diagnostic" });

// ============================================
// SIGNALR HUB - REAL-TIME NOTIFICATIONS
// ============================================
app.MapHub<NotificationHub>("/notificationHub");

// ============================================
// HANGFIRE DASHBOARD
// ============================================
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() }
});

// ============================================
// SEED ADMIN USER
// ============================================
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    // Create Roles
    string[] roles = { "Admin", "Customer" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
            Console.WriteLine($"✅ Role '{role}' created");
        }
    }

    // ✅ CREATE ADMIN USER
    string adminEmail = "subhanmaria16@gmail.com";
    string adminPassword = "Maria@789@@";

    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        adminUser = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            PhoneNumber = "+923286519808",
            PhoneNumberConfirmed = true,
            LockoutEnabled = true
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
            Console.WriteLine($"✅ Admin user created: {adminEmail}");
        }
        else
        {
            Console.WriteLine("❌ Failed to create admin:");
            foreach (var error in result.Errors)
            {
                Console.WriteLine($"  - {error.Description}");
            }
        }
    }
    else
    {
        Console.WriteLine($"✅ Admin user already exists: {adminEmail}");

        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
            Console.WriteLine($"✅ Added Admin role to existing user");
        }
    }

    // Create a sample customer
    string customerEmail = "customer@example.com";
    string customerPassword = "Customer@123";

    var customerUser = await userManager.FindByEmailAsync(customerEmail);

    if (customerUser == null)
    {
        customerUser = new IdentityUser
        {
            UserName = customerEmail,
            Email = customerEmail,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(customerUser, customerPassword);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(customerUser, "Customer");
            Console.WriteLine($"✅ Sample customer created: {customerEmail}");
        }
    }
}

app.Run();

// ============================================
// HANGFIRE AUTHORIZATION FILTER
// ============================================
public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        return httpContext.User?.Identity?.IsAuthenticated == true &&
               httpContext.User.IsInRole("Admin");
    }
}