using FootballManagement.Application.Repositories;
using FootballManagement.Domain.Entities;
using Microsoft.Extensions.Logging;
namespace FootballManagement.Application.Services;

public class PlayerService : IPlayerService
{
  private readonly IPlayerRepository _repository;
  private readonly ILogger<PlayerService> _logger;
  public PlayerService(IPlayerRepository repository, ILogger<PlayerService> logger)
  {
    _repository = repository;
    _logger = logger;
  }
  public async Task<List<Player>> GetPlayersAsync(CancellationToken cancellationToken = default)
  {
    _logger.LogInformation("Starting to retrieve players");
    var players = await _repository.GetAllAsync(cancellationToken);
    _logger.LogInformation("Successfully retrieved {PlayerCount} players", players.Count);

    return players;
  }

  public async Task<Player?> GetPlayerByIdAsync(int id, CancellationToken cancellationToken = default)
  {
    _logger.LogInformation("Starting to retrieve player with ID {PlayerId}", id);
    var player = await _repository.GetByIdAsync(id, cancellationToken);
    if (player is null)
    {
      _logger.LogWarning("Player with ID {PlayerId} was not found", id);
      return null;
    }
    _logger.LogInformation("Successfully retrieved player with ID {PlayerId}", id);
    return player;
  }
  public async Task<Player> CreatePlayerAsync(string name, string position, CancellationToken cancellationToken = default)
  {
    var player = new Player
    {
      Name = name,
      Position = position
    };
    _logger.LogInformation("Creating player with name {PlayerName} and position {PlayerPosition}", name, position);
    var createdPlayer = await _repository.AddAsync(player, cancellationToken);
    _logger.LogInformation("Successfully created player with ID {PlayerId}", createdPlayer.Id);
    return createdPlayer;
  }
}