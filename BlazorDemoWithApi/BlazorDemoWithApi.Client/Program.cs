using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.SignalR.Client;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddSingleton<HubConnection>(sp =>
{
    return new HubConnectionBuilder()
        .WithUrl(new Uri(builder.HostEnvironment.BaseAddress + "chathub"))
        .WithAutomaticReconnect()
        .Build();
});

builder.Services.AddScoped<HttpClient>();

await builder.Build().RunAsync();


