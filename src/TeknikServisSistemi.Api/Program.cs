using TeknikServisSistemi.Api.Endpoints;
using TeknikServisSistemi.Application.Services;
using TeknikServisSistemi.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddSingleton<BakimHesaplayici>();
builder.Services.AddSingleton<TekneKurallari>();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapTekneEndpoints();
app.MapServisTalebiEndpoints();

app.Run();
