using Microsoft.EntityFrameworkCore;
using SalesCommissions.Application.Interfaces;
using SalesCommissions.Application.Services;
using SalesCommissions.Persistence.Context;
using SalesCommissions.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICountryRuleRepository, CountryRuleRepository>();
builder.Services.AddScoped<ICommissionService, CommissionService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();
app.Run();