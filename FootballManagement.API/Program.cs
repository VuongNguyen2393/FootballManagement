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

//Middleware
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await Results.Problem(
            title: "Internal Server Error",
            detail: "An unexpected error occurred",
            statusCode: StatusCodes.Status500InternalServerError
        ).ExecuteAsync(context);
    });
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/players", async (IPlayerService playerService, CancellationToken cancellationToken) =>
{
    var players = await playerService.GetPlayersAsync(cancellationToken);
    return Results.Ok(players);
});

app.Run();

