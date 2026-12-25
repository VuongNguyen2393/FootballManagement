using FootballManagement.Application.Repositories;
using FootballManagement.Domain.Entities;
namespace FootballManagement.Application.Services;

public class PlayerService : IPlayerService
{
  private IPlayerRepository _repository;
  public PlayerService(IPlayerRepository repository)
  {
    _repository = repository;
  }
  public List<Player> GetPlayers()
  {
    return _repository.GetAll();
  }
}