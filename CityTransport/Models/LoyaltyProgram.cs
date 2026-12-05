using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CityTransport.Models;

public enum LoyaltyProgramType
{
    PercentageDiscount,
    FixedDiscount,
    CashbackPoints,
    FreeRideThreshold
}

public class LoyaltyProgram
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public LoyaltyProgramType Type { get; set; }

    /// <summary>
    /// Discount percentage (0-100) for PercentageDiscount type.
    /// </summary>
    [Column(TypeName = "decimal(5,2)")]
    public decimal? DiscountPercent { get; set; }

    /// <summary>
    /// Fixed discount amount for FixedDiscount type.
    /// </summary>
    [Column(TypeName = "decimal(10,2)")]
    public decimal? DiscountAmount { get; set; }

    /// <summary>
    /// Points awarded per ride for CashbackPoints type.
    /// </summary>
    public int? PointsPerRide { get; set; }

    /// <summary>
    /// Number of rides required for a free ticket for FreeRideThreshold type.
    /// </summary>
    public int? RidesRequiredForFreeTicket { get; set; }

    /// <summary>
    /// Minimum order amount required to apply this program.
    /// </summary>
    [Column(TypeName = "decimal(10,2)")]
    public decimal? MinOrderAmount { get; set; }

    public DateTime ValidFrom { get; set; } = DateTime.UtcNow;

    public DateTime? ValidTo { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PromoCode> PromoCodes { get; set; } = new List<PromoCode>();
}