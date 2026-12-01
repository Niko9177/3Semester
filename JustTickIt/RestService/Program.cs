using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.RestService.BusinessLogic;
using JustTickIt.RestService.BusinessLogic.Jwt;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<ICustomerLogic, CustomerLogic>();
builder.Services.AddScoped<ICustomerAccess, CustomerAccess>();

builder.Services.AddScoped<IOrderLogic, OrderLogic>();
builder.Services.AddScoped<IOrderAccess, OrderAccess>();

builder.Services.AddScoped<IUserLogic, UserLogic>();
builder.Services.AddScoped<IUserAccess, UserAccess>();

builder.Services.AddScoped<IAdminstratorAccess, AdminstratorAccess>();

builder.Services.AddScoped<ITicketLogic, TicketLogic>();
builder.Services.AddScoped<ITicketAccess, TicketAccess>();

builder.Services.AddScoped<IPerformanceAccess, PerformanceAccess>();
builder.Services.AddScoped<IPerformanceLogic, PerformanceLogic>();

builder.Services.AddScoped<ISectionLogic, SectionLogic>();
builder.Services.AddScoped<ISectionAccess, SectionAccess>();

builder.Services.AddScoped<IPerformanceItemLogic, PerformanceItemLogic>();
builder.Services.AddScoped<IPerformanceItemAccess, PerformanceItemAccess>();

builder.Services.AddScoped<ISeatAccess, SeatAccess>();

builder.Services.AddScoped<ITokenProvider, TokenProvider>();
builder.Services.AddScoped<AuthenticatorLogic>();
builder.Services.AddScoped<IAdminLogic, AdminLogic>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(validationoptions =>
    {
        validationoptions.RequireHttpsMetadata = false;
        validationoptions.TokenValidationParameters = new TokenValidationParameters
        {
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!)),
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            RoleClaimType = ClaimTypes.Role,
			ClockSkew = TimeSpan.Zero
        };

        // Cookies handling til JWT
        validationoptions.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                context.Token = context.Request.Cookies["access_token"];
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddOpenApi();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
