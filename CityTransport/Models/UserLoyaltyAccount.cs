using CityTransport.Entities;
using System.ComponentModel.DataAnnotations;

namespace CityTransport.Models;

public class UserLoyaltyAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid UserId { get; set; }

    public User? User { get; set; }

    /// <summary>
    /// Accumulated bonus points balance.
    /// </summary>
    public int PointsBalance { get; set; } = 0;

    /// <summary>
    /// Total number of completed rides used for free-ride thresholds.
    /// </summary>
    public int CompletedRidesCount { get; set; } = 0;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}