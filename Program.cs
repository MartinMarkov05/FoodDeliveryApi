using FoodDeliveryApi.Data;
using FoodDeliveryApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔌 Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🧩 Controllers
//builder.Services.AddControllers();
// builder.Services.AddControllers();
builder.Services.AddControllersWithViews()
       .AddRazorRuntimeCompilation();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();


// 📄 Swagger (много полезно)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. Добавяне на услуги за памет (Session изисква това)
builder.Services.AddDistributedMemoryCache();

// 2. Настройка на сесията
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Колко време се пази количката (напр. 30 мин)
    options.Cookie.HttpOnly = true;                // Защита срещу XSS атаки
    options.Cookie.IsEssential = true;             // Важно за GDPR (сесията ще работи без съгласие за бисквитки)
});

var app = builder.Build();

// 🌐 Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
} 
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.UseHttpsRedirection();

//app.MapControllers();
 // за CSS/JS/images

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

    using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Admin", "Owner", "Client" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

app.Run();