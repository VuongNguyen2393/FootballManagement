using Microsoft.EntityFrameworkCore;
using FootballManagement.Domain.Entities;

namespace FootballManagement.Infrastructure.Persistence;

public class FootballDbContext : DbContext
{
  public FootballDbContext(DbContextOptions<FootballDbContext> options) : base(options)
  {

  }
  public DbSet<Player> Players { get; set; }
}