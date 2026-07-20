using CoreIdentityWithOWIN.Models;
using CoreIdentityWithOWIN.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(op =>
    op.UseSqlServer(builder.Configuration.GetConnectionString("con")));


builder.Services.AddIdentity<IdentityUser, IdentityRole>(op =>
{
    op.Password.RequiredLength = 5;
    op.Password.RequireNonAlphanumeric = false;
    op.Password.RequireDigit = true;
    op.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders()
.AddDefaultUI(); 


builder.Services.ConfigureApplicationCookie(op =>
{
    op.LoginPath = "/Account/Login";
    op.AccessDeniedPath = "/Account/AccessDenied";
});


builder.Services.AddScoped<IFlightReservationRepository, FlightReservationRepository>();


builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "login",
    pattern: "signin",
    defaults: new { controller = "Account", action = "Login" });

app.MapControllerRoute(
    name: "register",
    pattern: "signup",
    defaults: new { controller = "Account", action = "Register" });

app.MapControllerRoute(
    name: "admin",
    pattern: "admin-panel",
    defaults: new { controller = "Admin", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages(); 

app.Run();