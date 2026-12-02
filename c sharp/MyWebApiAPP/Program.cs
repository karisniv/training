//using Scalar.AspNetCore;

using Scalar.AspNetCore;
using Serilog;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost", policy =>
    {
        policy.WithOrigins("http://127.0.0.1:5500", "http://localhost:5500")
    .AllowAnyHeader()
    .AllowAnyMethod();
    });
});
Log.Logger=new LoggerConfiguration().WriteTo.Console().WriteTo.File("logs/learn.log",rollingInterval:RollingInterval.Day).CreateLogger();
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddScoped<MyWebApiAPP.Models.AppDbContext>();
builder.Services.AddScoped<MyWebApiAPP.Services.SubjectMarkService>();
builder.Services.AddScoped<MyWebApiAPP.Services.ProductService>();
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.UseHttpsRedirection();
app.UseCors("AllowLocalhost");
app.MapGet("/welcome", () =>
{
    return "welcome  to.net api";
});
app.MapControllers();
app.Run();

