using System.Security;
using FootballManagement.Domain.Entities;

namespace FootballManagement.Application.Services;

public interface IPlayerService
{
  Task<List<Player>> GetPlayersAsync(CancellationToken cancellationToken = default);
}