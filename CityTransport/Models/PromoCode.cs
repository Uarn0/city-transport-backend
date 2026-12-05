using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CityTransport.Models;

public class PromoCode
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    public Guid? LoyaltyProgramId { get; set; }

    public LoyaltyProgram? LoyaltyProgram { get; set; }

    /// <summary>
    /// Discount percentage (0-100) if this promo code is standalone (not linked to a program).
    /// </summary>
    [Column(TypeName = "decimal(5,2)")]
    public decimal? DiscountPercent { get; set; }

    /// <summary>
    /// Fixed discount amount if this promo code is standalone.
    /// </summary>
    [Column(TypeName = "decimal(10,2)")]
    public decimal? DiscountAmount { get; set; }

    public int MaxUsages { get; set; } = 1;

    public int UsedCount { get; set; } = 0;

    public DateTime ValidFrom { get; set; } = DateTime.UtcNow;

    public DateTime? ValidTo { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}