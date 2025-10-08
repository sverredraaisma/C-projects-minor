using CAS.Backend.EFMappings;
using CAS.Backend.Repositories;
using CAS.Backend.Services;
using Microsoft.EntityFrameworkCore;
using Polly;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();


var connectionString =
    Environment.GetEnvironmentVariable("CursusAdministratieDB") ??
    builder.Configuration.GetConnectionString("CursusAdministratieDB");

builder.Services.AddDbContext<CasContext>(b =>
    b.UseNpgsql(connectionString)
);

builder.Services.AddScoped<ICursusRepository, CursusRepository>();
builder.Services.AddScoped<IInstantieImportService, InstantieImportService>();

var app = builder.Build();

Policy policy = Policy
    .Handle<Exception>()
    .WaitAndRetry(5, _ => TimeSpan.FromSeconds(3));

policy.Execute(() =>
{
    // Ensure database is created
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<CasContext>();
    context.Database.EnsureCreated();
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseHsts();
    
    app.MapOpenApi();
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/openapi/v1.json", "CAS API v1");
        o.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();