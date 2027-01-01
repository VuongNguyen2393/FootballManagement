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

  public async Task<Player?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
  {
    return await _context.Players.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
  }

  public async Task<Player> AddAsync(Player player, CancellationToken cancellationToken = default)
  {
    await _context.Players.AddAsync(player, cancellationToken);
    await _context.SaveChangesAsync(cancellationToken);
    return player;
  }
}