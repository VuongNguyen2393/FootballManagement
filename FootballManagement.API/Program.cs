using FootballManagement.Application.Repositories;
using FootballManagement.Application.Services;
using FootballManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using FootballManagement.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi();

builder.Services.AddDbContext<FootballDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/players", (IPlayerService playerservice) =>
{
    return Results.Ok(playerservice.GetPlayers());
});

app.Run();

