using FantasyInformator.App.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilog();
builder.AddBlazor();
builder.AddAppOptions();
builder.AddStateServices();

var app = builder.Build();

app.UseHttpPipeline();
app.MapBlazor();

await app.RunAsync();
