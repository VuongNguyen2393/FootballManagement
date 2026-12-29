using Microsoft.EntityFrameworkCore;
using FootballManagement.Application.Repositories;
using FootballManagement.Domain.Entities;
using FootballManagement.Infrastructure.Persistence;

namespace FootballManagement.Infrastructure.Repositories;

public class PlayerRepository : IPlayerRepository
{
  private readonly FootballDbContext _context;
  public PlayerRepository(FootballDbContext context)
  {
    _context = context;
  }

  public async Task<List<Player>> GetAllAsync(CancellationToken cancellationToken = default)
  {
    return await _context.Players.AsNoTracking().ToListAsync(cancellationToken);
  }
}