using FootballManagement.Application.Repositories;
using FootballManagement.Domain.Entities;

namespace FootballManagement.Infrastructure.Repositories;

public class InMemoryPlayerRepository : IPlayerRepository
{
  public Task<List<Player>> GetAllAsync(CancellationToken cancellationToken = default)
  {
    cancellationToken.ThrowIfCancellationRequested();
    return Task.FromResult(CreatePlayers());
  }

  public Task<Player?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
  {
    cancellationToken.ThrowIfCancellationRequested();
    var targetPlayer = CreatePlayers().FirstOrDefault(p => p.Id == id);
    return Task.FromResult(targetPlayer);
  }

  public Task<Player> AddAsync(Player player, CancellationToken cancellationToken = default)
  {
    cancellationToken.ThrowIfCancellationRequested();
    var players = CreatePlayers();
    players.Add(player);
    return Task.FromResult(player);
  }

  private static List<Player> CreatePlayers()
  {
    return new List<Player>
    {
        new Player { Id = 1, Name = "Messi", Position = "Forward" },
        new Player { Id = 2, Name = "Vuong", Position = "Midfielder" },
        new Player { Id = 3, Name = "Ronaldo", Position = "Forward" }
    };
  }
}