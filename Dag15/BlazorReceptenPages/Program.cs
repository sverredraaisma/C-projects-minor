using BlazorReceptenPages.Agents;
using BlazorReceptenPages.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var receptenAgentUrl =
    Environment.GetEnvironmentVariable("ReceptenAgentUrl") ??
    builder.Configuration["ReceptenAgentUrl"];

builder.Services.AddScoped<IReceptenAgent, ReceptenAgent>();
builder.Services.AddSingleton(new AgentUrl<ReceptenAgent>(receptenAgentUrl!));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();