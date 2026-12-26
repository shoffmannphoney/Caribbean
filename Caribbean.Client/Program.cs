using IFF.Client;
using GameCore;
using GameCore.Core;
using GameCore.Model;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Blazored.LocalStorage;


var builder = WebAssemblyHostBuilder.CreateDefault(args);

// the game: Caribbean Nightmare (game class for the framework, game specific parts of the UI)
IFGame.Register();
GameUI.Extension = new Caribbean.Client.CaribbeanGameUI();

// builder.RootComponents.Add<App>("#app");
// builder.RootComponents.Add<HeadOutlet>("head::after");

// Füge HttpClient als Singleton hinzu
builder.Services.AddBlazoredLocalStorage();

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
GlobalSpecs.HttpClientLS = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };


// Nur eine Registrierung für UIServices — als Scoped (IJSRuntime ist scoped in WASM)
builder.Services.AddScoped<UIServices>();

// GlobalSpecs bleibt singleton
builder.Services.AddSingleton<IGlobalSpecs, GlobalSpecs>();

// Die folgende Initialisierung wurde von Copilot als fehlerhaft angemerkt
/*
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = x = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddSingleton<UIServices,UIServices>();
builder.Services.AddSingleton<IFF.Client.Pages.Fullpage>(); // Registrieren Sie die Fullpage-Komponente
builder.Services.AddSingleton<IFF.Client.Pages.Toprow>(); // Registrieren Sie die Fullpage-Komponente
builder.Services.AddSingleton<IFF.Client.Pages.Game>(); // Registrieren Sie die Fullpage-Komponente
builder.Services.AddSingleton<IFF.Client.Pages.Home>(); // Registrieren Sie die Fullpage-Komponente
builder.Services.AddSingleton<IFF.Client.Pages.Info>(); // Registrieren Sie die Fullpage-Komponente
builder.Services.AddSingleton<IFF.Client.Pages.Log>(); // Registrieren Sie die Fullpage-Komponente
builder.Services.AddSingleton<IFF.Client.Pages.Quit>(); // Registrieren Sie die Fullpage-Komponente
builder.Services.AddSingleton<IFF.Client.Pages.Settings>(); // Registrieren Sie die Fullpage-Komponente
builder.Services.AddSingleton<IFF.Client.Pages.Story>(); // Registrieren Sie die Fullpage-Komponente

builder.Services.AddSingleton<IGlobalSpecs, GlobalSpecs>();
builder.Services.AddSingleton<IFF.Client.UIServices>();
// Register UIServices for dependency injection
*/

await builder.Build().RunAsync();

// class Store: see IFF.Client/Code/Store.cs