using System.ComponentModel.DataAnnotations;

namespace CityTransport.DTOs.Loyalty;

public enum LoyaltyProgramTypeDto
{
    PercentageDiscount,
    FixedDiscount,
    CashbackPoints,
    FreeRideThreshold
}

public class LoyaltyProgramDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public LoyaltyProgramTypeDto Type { get; set; }
    public decimal? DiscountPercent { get; set; }
    public decimal? DiscountAmount { get; set; }
    public int? PointsPerRide { get; set; }
    public int? RidesRequiredForFreeTicket { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int PromoCodeCount { get; set; }
}

public class CreateLoyaltyProgramRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public LoyaltyProgramTypeDto Type { get; set; }

    [Range(0, 100)]
    public decimal? DiscountPercent { get; set; }

    [Range(0, 100000)]
    public decimal? DiscountAmount { get; set; }

    [Range(1, 10000)]
    public int? PointsPerRide { get; set; }

    [Range(1, 1000)]
    public int? RidesRequiredForFreeTicket { get; set; }

    [Range(0, 100000)]
    public decimal? MinOrderAmount { get; set; }

    public DateTime ValidFrom { get; set; } = DateTime.UtcNow;

    public DateTime? ValidTo { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateLoyaltyProgramRequest
{
    [MaxLength(100)]
    public string? Name { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public LoyaltyProgramTypeDto? Type { get; set; }

    [Range(0, 100)]
    public decimal? DiscountPercent { get; set; }

    [Range(0, 100000)]
    public decimal? DiscountAmount { get; set; }

    [Range(1, 10000)]
    public int? PointsPerRide { get; set; }

    [Range(1, 1000)]
    public int? RidesRequiredForFreeTicket { get; set; }

    [Range(0, 100000)]
    public decimal? MinOrderAmount { get; set; }

    public DateTime? ValidFrom { get; set; }

    public DateTime? ValidTo { get; set; }

    public bool? IsActive { get; set; }
}

public class PromoCodeDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public Guid? LoyaltyProgramId { get; set; }
    public string? LoyaltyProgramName { get; set; }
    public decimal? DiscountPercent { get; set; }
    public decimal? DiscountAmount { get; set; }
    public int MaxUsages { get; set; }
    public int UsedCount { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsValid => IsActive && UsedCount < MaxUsages && (ValidTo == null || ValidTo > DateTime.UtcNow) && ValidFrom <= DateTime.UtcNow;
}

public class CreatePromoCodeRequest
{
    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    public Guid? LoyaltyProgramId { get; set; }

    [Range(0, 100)]
    public decimal? DiscountPercent { get; set; }

    [Range(0, 100000)]
    public decimal? DiscountAmount { get; set; }

    [Range(1, 1000000)]
    public int MaxUsages { get; set; } = 1;

    public DateTime ValidFrom { get; set; } = DateTime.UtcNow;

    public DateTime? ValidTo { get; set; }

    public bool IsActive { get; set; } = true;
}

public class ValidatePromoCodeRequest
{
    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Range(0, 100000)]
    public decimal OrderAmount { get; set; }
}

public class ValidatePromoCodeResponse
{
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }
    public decimal? DiscountPercent { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal DiscountedAmount { get; set; }
    public string PromoCode { get; set; } = string.Empty;
}

public class CalculateDiscountRequest
{
    public Guid? PromoCodeId { get; set; }

    [MaxLength(50)]
    public string? PromoCode { get; set; }

    [Range(0, 100000)]
    public decimal OrderAmount { get; set; }
}

public class CalculateDiscountResponse
{
    public decimal OriginalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public string? PromoCodeApplied { get; set; }
    public int PointsEarned { get; set; }
    public int RidesProgress { get; set; }
}

public class UserLoyaltyAccountDto
{
    public Guid UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public int PointsBalance { get; set; }
    public int CompletedRidesCount { get; set; }
    public int PointsToNextReward { get; set; }
    public int RidesToNextFreeTicket { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class LoyaltyProgramSummaryDto
{
    public int TotalPrograms { get; set; }
    public int ActivePrograms { get; set; }
    public int TotalPromoCodes { get; set; }
    public int ActivePromoCodes { get; set; }
    public int TotalUsages { get; set; }
    public decimal TotalDiscountsGiven { get; set; }
}