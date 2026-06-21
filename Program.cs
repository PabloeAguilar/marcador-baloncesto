using marcador_baloncesto.Components;
using marcador_baloncesto.Hubs;
using marcador_baloncesto.Services;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

    
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


builder.Services.AddRadzenComponents();
builder.Services.AddScoped<DialogService>();
builder.Services.AddSignalR();
builder.Services.AddScoped<ScoreHubClient>();
builder.Services.AddSingleton<GameStateService>();
builder.Services.AddScoped<AuthMemoryService>();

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


app.MapHub<ScoreHub>("/hubs/score");

app.Run();
