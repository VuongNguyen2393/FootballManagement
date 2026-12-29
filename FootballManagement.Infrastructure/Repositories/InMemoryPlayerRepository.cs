using FootballManagement.Application.Repositories;
using FootballManagement.Domain.Entities;

namespace FootballManagement.Infrastructure.Repositories;

public class InMemoryPlayerRepository : IPlayerRepository
{
  public Task<List<Player>> GetAllAsync(CancellationToken cancellationToken = default)
  {
    var players = new List<Player>
    {
      new Player
      {
        Id = 1,
        Name = "Messi",
        Position = "Forward"
      },
      new Player
      {
        Id = 2,
        Name = "Vuong",
        Position = "Middlefield"
      },
      new Player
            {
                Id = 2,
                Name = "Ronaldo",
                Position = "Forward"
            }

    };
    return Task.FromResult(players);
  }
}