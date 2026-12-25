using System.Security;
using FootballManagement.Domain.Entities;

namespace FootballManagement.Application.Services;

public interface IPlayerService
{
  List<Player> GetPlayers();
}