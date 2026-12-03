
using eCommerce.Application;
using eCommerce.Application.Contracts;
using eCommerce.Dal;
using eCommerce.Infrastructure;
using Microsoft.EntityFrameworkCore;
using eCommerce.Mvc.UI.Data;
using Microsoft.AspNetCore.Identity;
using eCommerce.Mvc.UI.Filters;
using eCommerce.Mvc.UI.CustomMiddlewares;   // ADDED (friend's)

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ECommerceDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("eCommConStr"));
});

builder.Services.AddDbContext<SecurityDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("eCommConStr"));
});

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<SecurityDbContext>();

// Register existing application and infrastructure services
builder.Services.AddInfrastructureRegistrations();
builder.Services.AddServiceRegistrations();

// Razorpay Configuration
var razorpayKeyId = builder.Configuration["Razorpay:KeyId"];
var razorpayKeySecret = builder.Configuration["Razorpay:KeySecret"];

if (string.IsNullOrWhiteSpace(razorpayKeyId) ||
    string.IsNullOrWhiteSpace(razorpayKeySecret))
{
    throw new InvalidOperationException(
        "Razorpay API credentials are missing. Check User Secrets.");
}

builder.Services.AddRazorpayRegistration(
    razorpayKeyId,
    razorpayKeySecret);

builder.Services.AddSession(sessionConfig =>
{
    sessionConfig.Cookie.HttpOnly = true;
    sessionConfig.Cookie.IsEssential = true;
    //sessionConfig.Cookie.Expiration = new TimeSpan(00, 10, 00);
});

builder.Services.AddControllersWithViews(config =>
{
    config.Filters.Add(new BajajGlobalFilter());   // FIXED: added ()
});

builder.Services.AddMemoryCache();
builder.Services.AddRazorPages();

var app = builder.Build();

// Ensure Orders and OrderItems tables exist in database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ECommerceDbContext>();
    db.Database.ExecuteSqlRaw(@"
        IF OBJECT_ID('dbo.Orders', 'U') IS NULL
        BEGIN
            CREATE TABLE dbo.Orders (
                OrderId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                OrderNumber NVARCHAR(100) NOT NULL,
                OrderDate DATETIME2 NOT NULL,
                CustomerId INT NOT NULL,
                UserEmail NVARCHAR(200) NOT NULL,
                CustomerName NVARCHAR(200) NOT NULL,
                CustomerPhone NVARCHAR(50) NOT NULL,
                ShippingAddress NVARCHAR(500) NOT NULL,
                City NVARCHAR(100) NOT NULL,
                Zipcode INT NOT NULL,
                PaymentMethod NVARCHAR(100) NOT NULL,
                PaymentStatus NVARCHAR(100) NOT NULL,
                PaymentId NVARCHAR(200) NOT NULL,
                SubTotal FLOAT NOT NULL,
                TotalDiscount FLOAT NOT NULL,
                GrandTotal FLOAT NOT NULL,
                CONSTRAINT FK_Orders_Customers_CustomerId FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId)
            );
        END
        IF OBJECT_ID('dbo.OrderItems', 'U') IS NULL
        BEGIN
            CREATE TABLE dbo.OrderItems (
                OrderItemId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                OrderId INT NOT NULL,
                ProductId INT NOT NULL,
                ProductName NVARCHAR(200) NOT NULL,
                CategoryName NVARCHAR(100) NOT NULL,
                Picture NVARCHAR(500) NULL,
                Size INT NOT NULL,
                Quantity INT NOT NULL,
                UnitPrice FLOAT NOT NULL,
                Discount INT NOT NULL,
                TotalPrice FLOAT NOT NULL,
                CONSTRAINT FK_OrderItems_Orders_OrderId FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE
            );
        END
    ");
}

// Configure the HTTP request pipeline.
// Configure the HTTP request pipeline.

// Our custom exception handling middleware
// Configure the HTTP request pipeline.

// Our custom exception handling middleware (must stay first)
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (!app.Environment.IsDevelopment())
{
    // The default HSTS value is 30 days.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

// ===== ADDED FROM FRIEND'S PROJECT: START =====
#region Seed Security Data
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var roles = new[] { "Admin", "Customer" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}
//Creating Users  - This block will get executed everytime the application starts/restarts. We are seeding the users
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    string adminUser = "admin@ecommerce.com";
    string adminPassword = "Welcome@123";
    if (await userManager.FindByEmailAsync(adminUser) == null)
    {
        var user = new ApplicationUser() { UserName = adminUser, Email = adminUser };
        await userManager.CreateAsync(user, adminPassword);
        await userManager.AddToRoleAsync(user, "Admin");
    }
}
#endregion

app.Use(async (context, next) =>
{
    Console.WriteLine($"Before fuction middleware: {context.Request.Path}");
    await next();
    Console.WriteLine($"After function middleware: {context.Request.Path}");
});

app.UseMiddleware<LoggingMiddleware>();
// ===== ADDED FROM FRIEND'S PROJECT: END =====

app.Run();