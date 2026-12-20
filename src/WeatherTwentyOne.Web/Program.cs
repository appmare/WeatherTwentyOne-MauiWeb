using WeatherTwentyOne;
using Mauneo.Hosting;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// The same MAUI app as the phone heads, served as a website by Mauneo.
app.MapMauneo(() => MauiProgram.CreateMauiApp(b => b.UseMauneo()), options =>
{
    options.Title = "Weather '21";
});

app.Run();
