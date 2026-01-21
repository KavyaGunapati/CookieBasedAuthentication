using DataAccess.Context;
using DataAccess.Repositories;
using Interfaces.IManager;
using Interfaces.IRepository;
using Managers;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;
Log.Logger=new LoggerConfiguration()
       .MinimumLevel.Debug()
       .WriteTo.Console()
       .WriteTo.File("logs/log.text",rollingInterval:RollingInterval.Day)
       .CreateLogger();
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme
    {
        Type=SecuritySchemeType.ApiKey,
        In=ParameterLocation.Header,
        Name="Authentication",
        Description="Bearer space token",
        Scheme="Bearer",
        BearerFormat="JWT"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference=new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
});
builder.Services.AddIdentity<IdentityUser,IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme=CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme=CookieAuthenticationDefaults.AuthenticationScheme;
}).AddCookie(options =>
{
   
    options.Events=new CookieAuthenticationEvents
    {
        OnRedirectToLogin = cnt =>
        {
            cnt.Response.StatusCode=StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        },
        OnRedirectToAccessDenied = cnt =>
        {
            cnt.Response.StatusCode=StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }
    };
    options.SlidingExpiration=true;
    options.ExpireTimeSpan=TimeSpan.FromHours(3);
    options.Cookie.Name="Authorization";
    options.Cookie.HttpOnly=true;
    options.Cookie.SecurePolicy=CookieSecurePolicy.None;
    options.Cookie.SameSite=SameSiteMode.Strict;
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
    options.AddPolicy("MinimumAgePolicy", policy => policy.RequireClaim("Age", "18"));
    //options.AddPolicy("CustomPolicy", policy => policy.RequireAssertion(context => context.User.HasClaim(c => c.Type == "Department" && c.Value == "IT")));
});
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(BaseRepository<>));
builder.Services.AddScoped<IAuthManager, AuthManager>();
builder.Services.AddScoped<ICategoryManager, CategoryManager>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

