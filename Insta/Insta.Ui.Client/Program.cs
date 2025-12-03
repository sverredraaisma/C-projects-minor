using Insta.Ui.Client.Dals;
using Insta.Ui.Shared.Dals;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddMudServices();
builder.Services.AddSingleton<ICommentDal, CommentDal>();

await builder.Build().RunAsync();