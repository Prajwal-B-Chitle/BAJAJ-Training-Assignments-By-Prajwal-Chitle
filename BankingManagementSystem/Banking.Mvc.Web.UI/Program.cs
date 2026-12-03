
using Banking.DAL;
using Banking.Repository;
using Banking.Application;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register MVC services
builder.Services.AddControllersWithViews();

// Register database context
builder.Services.AddDbContext<BankingDbContext>(
    options => options.UseSqlServer(
        "Server = PRAJWALASUS\\SQLEXPRESS;Database = PurchaseOrder;Integrated Security = true;Encrypt = true; Trust Server Certificate=True"));

// Register Repository
builder.Services.AddScoped<IBranchRepository, BranchRepository>();

// Register Application Service
builder.Services.AddScoped<BranchService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
