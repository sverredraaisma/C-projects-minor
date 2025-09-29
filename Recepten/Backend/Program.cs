using Backend.EFMappings;
using Backend.Repositories;
using Microsoft.EntityFrameworkCore;

const string connectionString = "Server=localhost,1433;Database=Northwind;User=SA;Password=Geheim_101;TrustServerCertificate=True;MultipleActiveResultSets=True;";
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IReceptenRepository, ReceptenRepository>();
builder.Services.AddDbContext<ReceptenContext>(b =>
    b.UseSqlServer(connectionString)
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/openapi/v1.json", "Recepten API v1");
        o.RoutePrefix = string.Empty;
    });
}

app.UseAuthorization();

app.MapControllers();

app.Run();