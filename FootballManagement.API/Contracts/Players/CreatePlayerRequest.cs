using System.ComponentModel.DataAnnotations;

namespace FootballManagement.API.Contracts.Players;

public class CreatePlayerRequest
{
  [Required]
  public string Name { get; set; } = string.Empty;
  [Required]
  public string Position { get; set; } = string.Empty;
}