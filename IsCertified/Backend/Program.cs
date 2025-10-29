using System.Collections.Immutable;
using Backend.EFMappings;
using Backend.Models;
using Backend.Repositories;
using Backend.Services;
using Microsoft.EntityFrameworkCore;
using Polly;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString = Environment.GetEnvironmentVariable("IsCertifiedDB")
    ?? builder.Configuration.GetConnectionString("IsCertifiedDB");

var documentStorageDirectory = Environment.GetEnvironmentVariable("DocumentPath") 
                               ?? builder.Configuration.GetSection("Storage")["DocumentPath"];
var websiteUrl = Environment.GetEnvironmentVariable("WebsiteUrl") 
                 ?? builder.Configuration["WebsiteUrl"];

builder.Services.AddDbContext<BackendContext>(b => b.UseNpgsql(connectionString));

builder.Services.AddScoped<IKeyGenService, KeyGenService>();
builder.Services.AddScoped<IKeyPairRepository, KeyPairRepository>();
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<IPdfWatermarkService, PdfWatermarkService>();
builder.Services.AddScoped<IQrCodeService, QrCodeService>();
builder.Services.AddSingleton(new CertificationWebsite(websiteUrl ?? "http://localhost:5000"));
builder.Services.AddSingleton<IDocumentStorage>(new DocumentStorage(documentStorageDirectory));

var app = builder.Build();

Policy policy = Policy
    .Handle<Exception>()
    .WaitAndRetry(5, _ => TimeSpan.FromSeconds(3));

policy.Execute(() =>
{
    // Ensure database is created
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<BackendContext>();
    context.Database.EnsureCreated();
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseHsts();
    
    app.MapOpenApi();
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/openapi/v1.json", "IsCertified Backend API v1");
        o.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();