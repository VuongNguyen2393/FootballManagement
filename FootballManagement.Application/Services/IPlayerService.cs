using FootballManagement.Domain.Entities;

namespace FootballManagement.Application.Services;

public interface IPlayerService
{
  Task<List<Player>> GetPlayersAsync(CancellationToken cancellationToken = default);
  Task<Player?> GetPlayerByIdAsync(int id, CancellationToken cancellationToken = default);
  Task<Player> CreatePlayerAsync(string name, string position, CancellationToken cancellationToken = default);
}