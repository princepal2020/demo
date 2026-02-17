using BlazorDemoWithApi.Client;
using BlazorDemoWithApi.Client.Pages;
using BlazorDemoWithApi.Components;

using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();
builder.Services.AddServerSideBlazor();
builder.Services.AddSignalR();

builder.Services.AddRazorComponents()
.AddInteractiveWebAssemblyComponents();
//builder.Services.AddScoped<HttpClient>();
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7082/") // server API URL
});

var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAntiforgery();

// Correct Mapping
app.MapRazorComponents<App>()
.AddInteractiveWebAssemblyRenderMode()
.AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(BlazorDemoWithApi.Client._Imports).Assembly);


//app.MapBlazorHub();
app.MapHub<ChatHub>("/chathub");
app.Run();
