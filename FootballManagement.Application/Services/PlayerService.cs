using FootballManagement.Application.Repositories;
using FootballManagement.Domain.Entities;
using Microsoft.Extensions.Logging;
namespace FootballManagement.Application.Services;

public class PlayerService : IPlayerService
{
  private IPlayerRepository _repository;
  private ILogger<PlayerService> _logger;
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
}