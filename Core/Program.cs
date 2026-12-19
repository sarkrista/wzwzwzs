using Core;
using Core.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp =>
	new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<MessageService>();
builder.Services.AddScoped<ForecastService>();
builder.Services.AddScoped<GeocodingService>();
builder.Services.AddScoped<MoonPhaseService>();
builder.Services.AddScoped<PopupService>();

await builder.Build().RunAsync();