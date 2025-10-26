using Website.Agents;
using Website.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var documentAgentUrl = 
    Environment.GetEnvironmentVariable("DocumentAgentUrl") ?? 
    builder.Configuration["DocumentAgentUrl"];

var keyAgentUrl = 
    Environment.GetEnvironmentVariable("KeyAgentUrl") ?? 
    builder.Configuration["KeyAgentUrl"];

builder.Services.AddScoped<IDocumentAgent, DocumentAgent>();
builder.Services.AddScoped<IKeyAgent, KeyAgent>();
builder.Services.AddSingleton(new AgentUrl<DocumentAgent>(documentAgentUrl!));
builder.Services.AddSingleton(new AgentUrl<KeyAgent>(keyAgentUrl!));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();