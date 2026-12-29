using FootballManagement.Domain.Entities;

namespace FootballManagement.Application.Repositories;

public interface IPlayerRepository
{
  Task<List<Player>> GetAllAsync(CancellationToken cancellationToken = default);
}