using Recepten.Service.EFMappings;
using Recepten.Service.Repositories;
using Microsoft.EntityFrameworkCore;
using Polly;
using Recepten.Service.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString =
    Environment.GetEnvironmentVariable("ReceptenDB") ??
    builder.Configuration.GetConnectionString("ReceptenDB");

builder.Services.AddDbContext<ReceptenContext>(b =>
    b.UseNpgsql(connectionString)
);
builder.Services.AddScoped<IReceptenRepository, ReceptenRepository>();

var app = builder.Build();

Policy policy = Policy
    .Handle<Exception>()
    .WaitAndRetry(5, _ => TimeSpan.FromSeconds(3));

app.UseHttpsRedirection();

policy.Execute(() =>
{
    // Ensure database is created
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<ReceptenContext>();
        context.Database.EnsureCreated();

        if (context.Recepten.Any()) return;
        
        var keukens = new List<Keuken>
        {
            new() { Naam = "Italiaans" },
            new() { Naam = "Frans" },
            new() { Naam = "Belgisch" }
        };

        context.Keukens.AddRange(keukens);
        context.SaveChanges();

        var recepten = new List<Recept>
        {
            new()
            {
                Naam = "Spaghetti Bolognese",
                Keuken = keukens[0],
                Ingrediënten = new List<Ingrediënt>
                {
                    new() { Naam = "Spaghetti", Hoeveelheid = 500, Eenheid = "gram" },
                    new() { Naam = "Gehakt", Hoeveelheid = 400, Eenheid = "gram" },
                    new() { Naam = "Tomatensaus", Hoeveelheid = 500, Eenheid = "ml" }
                }
            },
            new()
            {
                Naam = "Coq au Vin",
                Keuken = keukens[1],
                Ingrediënten = new List<Ingrediënt>
                {
                    new() { Naam = "Kip", Hoeveelheid = 1, Eenheid = "stuk" },
                    new() { Naam = "Rode Wijn", Hoeveelheid = 750, Eenheid = "ml" }
                }
            }
        };

        context.Recepten.AddRange(recepten);
        context.SaveChanges();
    }
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseHsts();
    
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