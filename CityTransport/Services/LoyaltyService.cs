using CityTransport.Data;
using CityTransport.DTOs.Loyalty;
using CityTransport.Entities;
using CityTransport.Models;
using Microsoft.EntityFrameworkCore;

namespace CityTransport.Services;

public class LoyaltyService : ILoyaltyService
{
    private readonly AppDbContext _context;

    public LoyaltyService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LoyaltyProgramDto>> GetAllLoyaltyProgramsAsync(bool activeOnly = false)
    {
        var query = _context.LoyaltyPrograms
            .Include(lp => lp.PromoCodes)
            .AsQueryable();

        if (activeOnly)
            query = query.Where(lp => lp.IsActive && (!lp.ValidTo.HasValue || lp.ValidTo > DateTime.UtcNow) && lp.ValidFrom <= DateTime.UtcNow);

        return await query
            .OrderByDescending(lp => lp.CreatedAt)
            .Select(lp => new LoyaltyProgramDto
            {
                Id = lp.Id,
                Name = lp.Name,
                Description = lp.Description,
                Type = (LoyaltyProgramTypeDto)lp.Type,
                DiscountPercent = lp.DiscountPercent,
                DiscountAmount = lp.DiscountAmount,
                PointsPerRide = lp.PointsPerRide,
                RidesRequiredForFreeTicket = lp.RidesRequiredForFreeTicket,
                MinOrderAmount = lp.MinOrderAmount,
                ValidFrom = lp.ValidFrom,
                ValidTo = lp.ValidTo,
                IsActive = lp.IsActive,
                CreatedAt = lp.CreatedAt,
                PromoCodeCount = lp.PromoCodes.Count
            })
            .ToListAsync();
    }

    public async Task<LoyaltyProgramDto?> GetLoyaltyProgramByIdAsync(Guid id)
    {
        var lp = await _context.LoyaltyPrograms
            .Include(lp => lp.PromoCodes)
            .FirstOrDefaultAsync(lp => lp.Id == id);

        if (lp == null) return null;

        return new LoyaltyProgramDto
        {
            Id = lp.Id,
            Name = lp.Name,
            Description = lp.Description,
            Type = (LoyaltyProgramTypeDto)lp.Type,
            DiscountPercent = lp.DiscountPercent,
            DiscountAmount = lp.DiscountAmount,
            PointsPerRide = lp.PointsPerRide,
            RidesRequiredForFreeTicket = lp.RidesRequiredForFreeTicket,
            MinOrderAmount = lp.MinOrderAmount,
            ValidFrom = lp.ValidFrom,
            ValidTo = lp.ValidTo,
            IsActive = lp.IsActive,
            CreatedAt = lp.CreatedAt,
            PromoCodeCount = lp.PromoCodes.Count
        };
    }

    public async Task<LoyaltyProgramDto> CreateLoyaltyProgramAsync(CreateLoyaltyProgramRequest request)
    {
        var lp = new LoyaltyProgram
        {
            Name = request.Name,
            Description = request.Description,
            Type = (LoyaltyProgramType)request.Type,
            DiscountPercent = request.DiscountPercent,
            DiscountAmount = request.DiscountAmount,
            PointsPerRide = request.PointsPerRide,
            RidesRequiredForFreeTicket = request.RidesRequiredForFreeTicket,
            MinOrderAmount = request.MinOrderAmount,
            ValidFrom = request.ValidFrom,
            ValidTo = request.ValidTo,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.LoyaltyPrograms.Add(lp);
        await _context.SaveChangesAsync();

        return await GetLoyaltyProgramByIdAsync(lp.Id)
            ?? throw new InvalidOperationException("Failed to retrieve created loyalty program.");
    }

    public async Task<LoyaltyProgramDto?> UpdateLoyaltyProgramAsync(Guid id, UpdateLoyaltyProgramRequest request)
    {
        var lp = await _context.LoyaltyPrograms.FindAsync(id);
        if (lp == null) return null;

        if (request.Name != null) lp.Name = request.Name;
        if (request.Description != null) lp.Description = request.Description;
        if (request.Type.HasValue) lp.Type = (LoyaltyProgramType)request.Type.Value;
        if (request.DiscountPercent.HasValue) lp.DiscountPercent = request.DiscountPercent.Value;
        if (request.DiscountAmount.HasValue) lp.DiscountAmount = request.DiscountAmount.Value;
        if (request.PointsPerRide.HasValue) lp.PointsPerRide = request.PointsPerRide.Value;
        if (request.RidesRequiredForFreeTicket.HasValue) lp.RidesRequiredForFreeTicket = request.RidesRequiredForFreeTicket.Value;
        if (request.MinOrderAmount.HasValue) lp.MinOrderAmount = request.MinOrderAmount.Value;
        if (request.ValidFrom.HasValue) lp.ValidFrom = request.ValidFrom.Value;
        if (request.ValidTo.HasValue) lp.ValidTo = request.ValidTo.Value;
        if (request.IsActive.HasValue) lp.IsActive = request.IsActive.Value;

        await _context.SaveChangesAsync();
        return await GetLoyaltyProgramByIdAsync(id);
    }

    public async Task<bool> DeleteLoyaltyProgramAsync(Guid id)
    {
        var lp = await _context.LoyaltyPrograms.FindAsync(id);
        if (lp == null) return false;

        _context.LoyaltyPrograms.Remove(lp);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleLoyaltyProgramAsync(Guid id, bool isActive)
    {
        var lp = await _context.LoyaltyPrograms.FindAsync(id);
        if (lp == null) return false;

        lp.IsActive = isActive;
        await _context.SaveChangesAsync();
        return true;
    }

    // --- Promo Code CRUD ---

    public async Task<List<PromoCodeDto>> GetAllPromoCodesAsync(bool activeOnly = false)
    {
        var query = _context.PromoCodes
            .Include(p => p.LoyaltyProgram)
            .AsQueryable();

        if (activeOnly)
            query = query.Where(p => p.IsActive && (!p.ValidTo.HasValue || p.ValidTo > DateTime.UtcNow) && p.ValidFrom <= DateTime.UtcNow && p.UsedCount < p.MaxUsages);

        return await query
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PromoCodeDto
            {
                Id = p.Id,
                Code = p.Code,
                LoyaltyProgramId = p.LoyaltyProgramId,
                LoyaltyProgramName = p.LoyaltyProgram != null ? p.LoyaltyProgram.Name : null,
                DiscountPercent = p.DiscountPercent,
                DiscountAmount = p.DiscountAmount,
                MaxUsages = p.MaxUsages,
                UsedCount = p.UsedCount,
                ValidFrom = p.ValidFrom,
                ValidTo = p.ValidTo,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<PromoCodeDto?> GetPromoCodeByIdAsync(Guid id)
    {
        var p = await _context.PromoCodes
            .Include(p => p.LoyaltyProgram)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (p == null) return null;
        return MapToPromoCodeDto(p);
    }

    public async Task<PromoCodeDto?> GetPromoCodeByCodeAsync(string code)
    {
        var normalized = code.Trim().ToUpperInvariant();
        var p = await _context.PromoCodes
            .Include(p => p.LoyaltyProgram)
            .FirstOrDefaultAsync(p => p.Code == normalized);

        if (p == null) return null;
        return MapToPromoCodeDto(p);
    }

    public async Task<PromoCodeDto> CreatePromoCodeAsync(CreatePromoCodeRequest request)
    {
        var normalizedCode = request.Code.Trim().ToUpperInvariant();

        var existing = await _context.PromoCodes.AnyAsync(p => p.Code == normalizedCode);
        if (existing)
            throw new InvalidOperationException($"Промокод '{normalizedCode}' вже існує.");

        var promo = new PromoCode
        {
            Code = normalizedCode,
            LoyaltyProgramId = request.LoyaltyProgramId,
            DiscountPercent = request.DiscountPercent,
            DiscountAmount = request.DiscountAmount,
            MaxUsages = request.MaxUsages,
            UsedCount = 0,
            ValidFrom = request.ValidFrom,
            ValidTo = request.ValidTo,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.PromoCodes.Add(promo);
        await _context.SaveChangesAsync();

        var result = await GetPromoCodeByIdAsync(promo.Id);
        return result ?? throw new InvalidOperationException("Failed to retrieve created promo code.");
    }

    public async Task<PromoCodeDto?> UpdatePromoCodeAsync(Guid id, CreatePromoCodeRequest request)
    {
        var promo = await _context.PromoCodes.FindAsync(id);
        if (promo == null) return null;

        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        var codeExists = await _context.PromoCodes.AnyAsync(p => p.Code == normalizedCode && p.Id != id);
        if (codeExists)
            throw new InvalidOperationException($"Промокод '{normalizedCode}' вже існує.");

        promo.Code = normalizedCode;
        promo.LoyaltyProgramId = request.LoyaltyProgramId;
        promo.DiscountPercent = request.DiscountPercent;
        promo.DiscountAmount = request.DiscountAmount;
        promo.MaxUsages = request.MaxUsages;
        promo.ValidFrom = request.ValidFrom;
        promo.ValidTo = request.ValidTo;
        promo.IsActive = request.IsActive;

        await _context.SaveChangesAsync();
        return await GetPromoCodeByIdAsync(id);
    }

    public async Task<bool> DeletePromoCodeAsync(Guid id)
    {
        var promo = await _context.PromoCodes.FindAsync(id);
        if (promo == null) return false;

        _context.PromoCodes.Remove(promo);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> TogglePromoCodeAsync(Guid id, bool isActive)
    {
        var promo = await _context.PromoCodes.FindAsync(id);
        if (promo == null) return false;

        promo.IsActive = isActive;
        await _context.SaveChangesAsync();
        return true;
    }

    // --- Validation & Calculation ---

    public async Task<ValidatePromoCodeResponse> ValidatePromoCodeAsync(ValidatePromoCodeRequest request)
    {
        var normalized = request.Code.Trim().ToUpperInvariant();
        var promo = await _context.PromoCodes
            .Include(p => p.LoyaltyProgram)
            .FirstOrDefaultAsync(p => p.Code == normalized);

        if (promo == null)
            return new ValidatePromoCodeResponse
            {
                IsValid = false,
                ErrorMessage = "Промокод не знайдено.",
                PromoCode = normalized
            };

        if (!promo.IsActive)
            return new ValidatePromoCodeResponse
            {
                IsValid = false,
                ErrorMessage = "Промокод деактивований.",
                PromoCode = normalized
            };

        if (promo.UsedCount >= promo.MaxUsages)
            return new ValidatePromoCodeResponse
            {
                IsValid = false,
                ErrorMessage = "Ліміт використань промокоду вичерпано.",
                PromoCode = normalized
            };

        if (promo.ValidFrom > DateTime.UtcNow)
            return new ValidatePromoCodeResponse
            {
                IsValid = false,
                ErrorMessage = "Промокод ще не діє.",
                PromoCode = normalized
            };

        if (promo.ValidTo.HasValue && promo.ValidTo.Value <= DateTime.UtcNow)
            return new ValidatePromoCodeResponse
            {
                IsValid = false,
                ErrorMessage = "Термін дії промокоду закінчився.",
                PromoCode = normalized
            };

        // Check linked loyalty program validity
        if (promo.LoyaltyProgram != null)
        {
            if (!promo.LoyaltyProgram.IsActive)
                return new ValidatePromoCodeResponse
                {
                    IsValid = false,
                    ErrorMessage = "Пов'язана програма лояльності деактивована.",
                    PromoCode = normalized
                };

            if (promo.LoyaltyProgram.ValidFrom > DateTime.UtcNow)
                return new ValidatePromoCodeResponse
                {
                    IsValid = false,
                    ErrorMessage = "Пов'язана програма лояльності ще не діє.",
                    PromoCode = normalized
                };

            if (promo.LoyaltyProgram.ValidTo.HasValue && promo.LoyaltyProgram.ValidTo.Value <= DateTime.UtcNow)
                return new ValidatePromoCodeResponse
                {
                    IsValid = false,
                    ErrorMessage = "Термін дії пов'язаної програми лояльності закінчився.",
                    PromoCode = normalized
                };
        }

        // Check min order amount
        var minAmount = promo.LoyaltyProgram?.MinOrderAmount;
        if (minAmount.HasValue && request.OrderAmount < minAmount.Value)
            return new ValidatePromoCodeResponse
            {
                IsValid = false,
                ErrorMessage = $"Мінімальна сума замовлення для промокоду: {minAmount.Value:F2}.",
                PromoCode = normalized
            };

        // Calculate discount
        var discountAmount = CalculateDiscountValue(promo, request.OrderAmount);
        var discountedAmount = Math.Max(0, request.OrderAmount - discountAmount);

        return new ValidatePromoCodeResponse
        {
            IsValid = true,
            ErrorMessage = null,
            DiscountPercent = promo.DiscountPercent,
            DiscountAmount = discountAmount,
            DiscountedAmount = discountedAmount,
            PromoCode = normalized
        };
    }

    public async Task<CalculateDiscountResponse> CalculateDiscountAsync(CalculateDiscountRequest request)
    {
        PromoCode? promo = null;

        if (request.PromoCodeId.HasValue)
        {
            promo = await _context.PromoCodes.FindAsync(request.PromoCodeId.Value);
        }
        else if (!string.IsNullOrWhiteSpace(request.PromoCode))
        {
            var normalized = request.PromoCode.Trim().ToUpperInvariant();
            promo = await _context.PromoCodes.FirstOrDefaultAsync(p => p.Code == normalized);
        }

        var originalAmount = request.OrderAmount;
        var discountAmount = 0m;
        string? appliedCode = null;

        if (promo != null && promo.IsActive && promo.UsedCount < promo.MaxUsages)
        {
            if (promo.ValidFrom <= DateTime.UtcNow && (!promo.ValidTo.HasValue || promo.ValidTo > DateTime.UtcNow))
            {
                discountAmount = CalculateDiscountValue(promo, originalAmount);
                appliedCode = promo.Code;
            }
        }

        var finalAmount = Math.Max(0, originalAmount - discountAmount);

        // Calculate points earned (1 point per 10 UAH spent after discount, min 0)
        var pointsEarned = (int)(finalAmount / 10m);
        var ridesProgress = 1;

        return new CalculateDiscountResponse
        {
            OriginalAmount = originalAmount,
            DiscountAmount = discountAmount,
            FinalAmount = finalAmount,
            PromoCodeApplied = appliedCode,
            PointsEarned = pointsEarned,
            RidesProgress = ridesProgress
        };
    }

    // --- User Loyalty Account ---

    public async Task<UserLoyaltyAccountDto?> GetUserLoyaltyAccountAsync(Guid userId)
    {
        var account = await _context.UserLoyaltyAccounts
            .FirstOrDefaultAsync(ula => ula.UserId == userId);

        if (account == null) return null;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

        int pointsToNextReward = 0;
        int ridesToNextFreeTicket = 0;

        var bestCashback = await _context.LoyaltyPrograms
            .Where(lp => lp.IsActive && lp.Type == LoyaltyProgramType.CashbackPoints && lp.PointsPerRide.HasValue)
            .OrderByDescending(lp => lp.PointsPerRide)
            .FirstOrDefaultAsync();

        if (bestCashback != null && bestCashback.PointsPerRide.HasValue)
        {
            pointsToNextReward = Math.Max(0, bestCashback.PointsPerRide.Value - (account.PointsBalance % bestCashback.PointsPerRide.Value));
        }

        var bestFreeRide = await _context.LoyaltyPrograms
            .Where(lp => lp.IsActive && lp.Type == LoyaltyProgramType.FreeRideThreshold && lp.RidesRequiredForFreeTicket.HasValue)
            .OrderByDescending(lp => lp.RidesRequiredForFreeTicket)
            .FirstOrDefaultAsync();

        if (bestFreeRide != null && bestFreeRide.RidesRequiredForFreeTicket.HasValue)
        {
            ridesToNextFreeTicket = Math.Max(0, bestFreeRide.RidesRequiredForFreeTicket.Value - (account.CompletedRidesCount % bestFreeRide.RidesRequiredForFreeTicket.Value));
        }

        return new UserLoyaltyAccountDto
        {
            UserId = account.UserId,
            UserEmail = user?.Email ?? string.Empty,
            PointsBalance = account.PointsBalance,
            CompletedRidesCount = account.CompletedRidesCount,
            PointsToNextReward = pointsToNextReward,
            RidesToNextFreeTicket = ridesToNextFreeTicket,
            UpdatedAt = account.UpdatedAt
        };
    }

    public async Task AccruePointsAsync(Guid userId, int points, int ridesCount = 1)
    {
        var account = await _context.UserLoyaltyAccounts
            .FirstOrDefaultAsync(ula => ula.UserId == userId);

        if (account == null)
        {
            account = new UserLoyaltyAccount
            {
                UserId = userId,
                PointsBalance = points,
                CompletedRidesCount = ridesCount,
                UpdatedAt = DateTime.UtcNow
            };
            _context.UserLoyaltyAccounts.Add(account);
        }
        else
        {
            account.PointsBalance += points;
            account.CompletedRidesCount += ridesCount;
            account.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    public async Task<RedeemFreeRideResult> RedeemFreeRideAsync(Guid userId)
    {
        var account = await _context.UserLoyaltyAccounts
            .FirstOrDefaultAsync(ula => ula.UserId == userId);

        if (account == null)
        {
            return new RedeemFreeRideResult
            {
                Success = false,
                ErrorMessage = "Обліковий запис лояльності не знайдено."
            };
        }

        var bestFreeRide = await _context.LoyaltyPrograms
            .Where(lp => lp.IsActive && lp.Type == LoyaltyProgramType.FreeRideThreshold && lp.RidesRequiredForFreeTicket.HasValue)
            .OrderBy(lp => lp.RidesRequiredForFreeTicket)
            .FirstOrDefaultAsync();

        if (bestFreeRide == null || !bestFreeRide.RidesRequiredForFreeTicket.HasValue)
        {
            return new RedeemFreeRideResult
            {
                Success = false,
                ErrorMessage = "Немає активної програми безкоштовних поїздок.",
                RemainingPoints = account.PointsBalance,
                RemainingRides = account.CompletedRidesCount
            };
        }

        var requiredRides = bestFreeRide.RidesRequiredForFreeTicket.Value;
        if (account.CompletedRidesCount < requiredRides)
        {
            return new RedeemFreeRideResult
            {
                Success = false,
                ErrorMessage = $"Недостатньо поїздок. Потрібно: {requiredRides}, є: {account.CompletedRidesCount}.",
                RemainingPoints = account.PointsBalance,
                RemainingRides = account.CompletedRidesCount
            };
        }

        account.CompletedRidesCount -= requiredRides;
        account.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return new RedeemFreeRideResult
        {
            Success = true,
            RemainingPoints = account.PointsBalance,
            RemainingRides = account.CompletedRidesCount
        };
    }

    // --- Summary ---

    public async Task<LoyaltyProgramSummaryDto> GetLoyaltySummaryAsync()
    {
        var now = DateTime.UtcNow;

        var totalPrograms = await _context.LoyaltyPrograms.CountAsync();
        var activePrograms = await _context.LoyaltyPrograms
            .CountAsync(lp => lp.IsActive && lp.ValidFrom <= now && (!lp.ValidTo.HasValue || lp.ValidTo > now));

        var totalPromoCodes = await _context.PromoCodes.CountAsync();
        var activePromoCodes = await _context.PromoCodes
            .CountAsync(p => p.IsActive && p.UsedCount < p.MaxUsages && p.ValidFrom <= now && (!p.ValidTo.HasValue || p.ValidTo > now));

        var totalUsages = await _context.PromoCodes.SumAsync(p => (int?)p.UsedCount) ?? 0;
        var totalDiscounts = await _context.Orders
            .Where(o => o.DiscountAmount > 0)
            .SumAsync(o => (decimal?)o.DiscountAmount) ?? 0m;

        return new LoyaltyProgramSummaryDto
        {
            TotalPrograms = totalPrograms,
            ActivePrograms = activePrograms,
            TotalPromoCodes = totalPromoCodes,
            ActivePromoCodes = activePromoCodes,
            TotalUsages = totalUsages,
            TotalDiscountsGiven = totalDiscounts
        };
    }

    // --- Helpers ---

    private static PromoCodeDto MapToPromoCodeDto(PromoCode p)
    {
        return new PromoCodeDto
        {
            Id = p.Id,
            Code = p.Code,
            LoyaltyProgramId = p.LoyaltyProgramId,
            LoyaltyProgramName = p.LoyaltyProgram?.Name,
            DiscountPercent = p.DiscountPercent,
            DiscountAmount = p.DiscountAmount,
            MaxUsages = p.MaxUsages,
            UsedCount = p.UsedCount,
            ValidFrom = p.ValidFrom,
            ValidTo = p.ValidTo,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt
        };
    }

    private static decimal CalculateDiscountValue(PromoCode promo, decimal orderAmount)
    {
        var discountPercent = promo.DiscountPercent ?? promo.LoyaltyProgram?.DiscountPercent;
        var discountAmount = promo.DiscountAmount ?? promo.LoyaltyProgram?.DiscountAmount;

        if (discountPercent.HasValue && discountPercent.Value > 0)
        {
            return orderAmount * (discountPercent.Value / 100m);
        }

        if (discountAmount.HasValue && discountAmount.Value > 0)
        {
            return Math.Min(discountAmount.Value, orderAmount);
        }

        return 0m;
    }
}