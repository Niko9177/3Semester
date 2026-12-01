using JustTickIt.WebAppMVC.BusinessLogic;
using JustTickIt.WebAppMVC.ServiceAccess;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<OrderFlowLogic>();
builder.Services.AddScoped<AdminAuthLogic>();

// Tilføj service access klasser til dependency injection container, så de kan bruges i controllers og logic klasser


builder.Services.AddScoped<IAdminServiceAccess, AdminServiceAccess>();
builder.Services.AddScoped<ICustomerServiceAccess, CustomerServiceAccess>();
builder.Services.AddScoped<IPerformanceServiceAccess, PerformanceServiceAccess>();
builder.Services.AddScoped<IPerformanceItemServiceAccess, PerformanceItemServiceAccess>();
builder.Services.AddScoped<ISeatServiceAccess, SeatServiceAccess>();
builder.Services.AddScoped<IOrderServiceAccess, OrderServiceAccess>();
builder.Services.AddScoped<ITicketServiceAccess, TicketServiceAccess>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddSession();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Login";
        options.AccessDeniedPath = "/Admin/AccessDenied";
    });

builder.Services.AddAuthorization();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
