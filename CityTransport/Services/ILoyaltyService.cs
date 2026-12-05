using CityTransport.DTOs.Loyalty;

namespace CityTransport.Services;

public interface ILoyaltyService
{
    // Loyalty Program CRUD
    Task<List<LoyaltyProgramDto>> GetAllLoyaltyProgramsAsync(bool activeOnly = false);
    Task<LoyaltyProgramDto?> GetLoyaltyProgramByIdAsync(Guid id);
    Task<LoyaltyProgramDto> CreateLoyaltyProgramAsync(CreateLoyaltyProgramRequest request);
    Task<LoyaltyProgramDto?> UpdateLoyaltyProgramAsync(Guid id, UpdateLoyaltyProgramRequest request);
    Task<bool> DeleteLoyaltyProgramAsync(Guid id);
    Task<bool> ToggleLoyaltyProgramAsync(Guid id, bool isActive);

    // Promo Code CRUD
    Task<List<PromoCodeDto>> GetAllPromoCodesAsync(bool activeOnly = false);
    Task<PromoCodeDto?> GetPromoCodeByIdAsync(Guid id);
    Task<PromoCodeDto?> GetPromoCodeByCodeAsync(string code);
    Task<PromoCodeDto> CreatePromoCodeAsync(CreatePromoCodeRequest request);
    Task<PromoCodeDto?> UpdatePromoCodeAsync(Guid id, CreatePromoCodeRequest request);
    Task<bool> DeletePromoCodeAsync(Guid id);
    Task<bool> TogglePromoCodeAsync(Guid id, bool isActive);

    // Validation & Calculation
    Task<ValidatePromoCodeResponse> ValidatePromoCodeAsync(ValidatePromoCodeRequest request);
    Task<CalculateDiscountResponse> CalculateDiscountAsync(CalculateDiscountRequest request);

    // User Loyalty Account
    Task<UserLoyaltyAccountDto?> GetUserLoyaltyAccountAsync(Guid userId);
    Task AccruePointsAsync(Guid userId, int points, int ridesCount = 1);
    Task<RedeemFreeRideResult> RedeemFreeRideAsync(Guid userId);

    // Summary
    Task<LoyaltyProgramSummaryDto> GetLoyaltySummaryAsync();
}

public class RedeemFreeRideResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public int RemainingPoints { get; set; }
    public int RemainingRides { get; set; }
}