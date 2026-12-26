using GameCore;
using IFF.Server;

// Start project of Caribbean Nightmare: hosts the IFF server and the WASM client Caribbean.Client.
var builder = WebApplication.CreateBuilder(args);

// Konfiguriere den Port für die publizierte App
#if !DEBUG
builder.WebHost.UseUrls("http://*:7192", "https://*:5422");
#endif

// the game (also for prerendering on the server): game class for the framework, game specific parts of the UI
IFGame.Register();
IFF.Client.GameUI.Extension = new Caribbean.Client.CaribbeanGameUI();

// IFF server; the game components (Caribbean.Client: map) are an additional routable assembly
builder.AddIffServer(typeof(Caribbean.Client.CaribbeanGameUI).Assembly);

var app = builder.Build();
app.UseIffServer();
app.Run();