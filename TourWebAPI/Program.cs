using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;
using TourWebAPI.Data;
using TourWebAPI.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<ITouristService, TouristService>();
builder.Services.AddScoped<ILoginService, LoginService>();
//builder.Services.AddDbContext<TouristDbContext>(options => options.UseSqlServer("Server=DESKTOP-425K612\\SQLEXPRESS;Database=TouristDb;Trusted_Connection=True;TrustServerCertificate=True;"));
builder.Services.AddDbContext<TouristDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("TouristDb")));

var jwtSettings = builder.Configuration.GetSection("JwtSettings"); 
builder.Services.AddAuthentication(options => 
{ options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; 
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; }).AddJwtBearer(options => 
    { options.TokenValidationParameters = new TokenValidationParameters { ValidateIssuer = true, ValidateAudience = true,
        ValidateLifetime = true, ValidateIssuerSigningKey = true, ValidIssuer = jwtSettings["Issuer"], ValidAudience = jwtSettings["Audience"], IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]!)) }; });
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();