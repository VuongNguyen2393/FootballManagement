using FootballManagement.Domain.Entities;

namespace FootballManagement.Application.Repositories;

public interface IPlayerRepository
{
  List<Player> GetAll();
}