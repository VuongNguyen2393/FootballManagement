using FootballManagement.Application.Repositories;
using FootballManagement.Application.Services;
using FootballManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using FootballManagement.Infrastructure.Persistence;
using FootballManagement.API.Contracts.Players;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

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

app.Use(async (context, next) =>
{
    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
    using (logger.BeginScope(new Dictionary<string, object>
    {
        ["RequestId"] = context.TraceIdentifier
    }))
    {
        await next(context);
    }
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

app.MapGet("api/players/{id:int}", async (int id, IPlayerService playerService, CancellationToken cancellationToken) =>
{
    var player = await playerService.GetPlayerByIdAsync(id, cancellationToken);
    if (player is null)
    {
        return Results.NotFound();
    }
    return Results.Ok(player);
});

app.MapPost("api/players", async ([FromBody] CreatePlayerRequest request, [FromServices] IPlayerService service, CancellationToken cancellationToken = default) =>
{
    if (String.IsNullOrWhiteSpace(request.Name) || String.IsNullOrWhiteSpace(request.Position))
    {
        return Results.BadRequest(new
        {
            Message = "Name and Position are required"
        });
    }
    var player = await service.CreatePlayerAsync(request.Name, request.Position, cancellationToken);
    return Results.Created($"/api/players/{player.Id}", player);
});

app.Run();

