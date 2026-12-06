using CityTransport.Data;
using CityTransport.DTOs.Loyalty;
using CityTransport.Entities;
using CityTransport.Models;
using CityTransport.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CityTransport.Tests;

public class LoyaltyServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _dbContext;
    private readonly ILoyaltyService _service;

    private readonly Guid _userId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public LoyaltyServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new AppDbContext(options);
        _dbContext.Database.EnsureCreated();

        _dbContext.Users.Add(new User
        {
            Id = _userId,
            Email = "test@citytransport.local",
            FullName = "Тестовий Користувач",
            Role = UserRoles.Passenger
        });

        _dbContext.SaveChanges();

        _service = new LoyaltyService(_dbContext);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }

    // --- Loyalty Program Tests ---

    [Fact]
    public async Task CreateLoyaltyProgramAsync_ValidRequest_CreatesProgram()
    {
        var request = new CreateLoyaltyProgramRequest
        {
            Name = "Знижка 10%",
            Description = "Знижка 10% на всі квитки",
            Type = LoyaltyProgramTypeDto.PercentageDiscount,
            DiscountPercent = 10,
            MinOrderAmount = 30,
            IsActive = true
        };

        var result = await _service.CreateLoyaltyProgramAsync(request);

        Assert.Equal("Знижка 10%", result.Name);
        Assert.Equal(LoyaltyProgramTypeDto.PercentageDiscount, result.Type);
        Assert.Equal(10, result.DiscountPercent);
        Assert.Equal(30, result.MinOrderAmount);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task GetAllLoyaltyProgramsAsync_ReturnsCreatedPrograms()
    {
        await _service.CreateLoyaltyProgramAsync(new CreateLoyaltyProgramRequest
        {
            Name = "Тестова програма",
            Type = LoyaltyProgramTypeDto.FixedDiscount,
            DiscountAmount = 5,
            IsActive = true
        });

        var programs = await _service.GetAllLoyaltyProgramsAsync();

        Assert.Single(programs);
        Assert.Equal("Тестова програма", programs[0].Name);
    }

    [Fact]
    public async Task GetAllLoyaltyProgramsAsync_ActiveOnly_FiltersInactive()
    {
        await _service.CreateLoyaltyProgramAsync(new CreateLoyaltyProgramRequest
        {
            Name = "Активна",
            Type = LoyaltyProgramTypeDto.PercentageDiscount,
            DiscountPercent = 10,
            IsActive = true
        });
        await _service.CreateLoyaltyProgramAsync(new CreateLoyaltyProgramRequest
        {
            Name = "Неактивна",
            Type = LoyaltyProgramTypeDto.PercentageDiscount,
            DiscountPercent = 20,
            IsActive = false
        });

        var active = await _service.GetAllLoyaltyProgramsAsync(activeOnly: true);

        Assert.Single(active);
        Assert.Equal("Активна", active[0].Name);
    }

    [Fact]
    public async Task UpdateLoyaltyProgramAsync_ValidRequest_UpdatesProgram()
    {
        var created = await _service.CreateLoyaltyProgramAsync(new CreateLoyaltyProgramRequest
        {
            Name = "Старе ім'я",
            Type = LoyaltyProgramTypeDto.PercentageDiscount,
            DiscountPercent = 10,
            IsActive = true
        });

        var updated = await _service.UpdateLoyaltyProgramAsync(created.Id, new UpdateLoyaltyProgramRequest
        {
            Name = "Нове ім'я",
            DiscountPercent = 20,
            IsActive = true
        });

        Assert.NotNull(updated);
        Assert.Equal("Нове ім'я", updated.Name);
        Assert.Equal(20, updated.DiscountPercent);
    }

    [Fact]
    public async Task ToggleLoyaltyProgramAsync_ChangesIsActive()
    {
        var created = await _service.CreateLoyaltyProgramAsync(new CreateLoyaltyProgramRequest
        {
            Name = "Тест",
            Type = LoyaltyProgramTypeDto.PercentageDiscount,
            DiscountPercent = 10,
            IsActive = true
        });

        var result = await _service.ToggleLoyaltyProgramAsync(created.Id, false);

        Assert.True(result);
        var program = await _service.GetLoyaltyProgramByIdAsync(created.Id);
        Assert.False(program!.IsActive);
    }

    // --- Promo Code Tests ---

    [Fact]
    public async Task CreatePromoCodeAsync_ValidRequest_CreatesPromoCode()
    {
        var program = await _service.CreateLoyaltyProgramAsync(new CreateLoyaltyProgramRequest
        {
            Name = "Програма для промокоду",
            Type = LoyaltyProgramTypeDto.PercentageDiscount,
            DiscountPercent = 15,
            IsActive = true
        });

        var request = new CreatePromoCodeRequest
        {
            Code = "SAVE15",
            LoyaltyProgramId = program.Id,
            DiscountPercent = 15,
            MaxUsages = 10,
            IsActive = true
        };

        var result = await _service.CreatePromoCodeAsync(request);

        Assert.Equal("SAVE15", result.Code);
        Assert.Equal(program.Id, result.LoyaltyProgramId);
        Assert.Equal(15, result.DiscountPercent);
        Assert.Equal(10, result.MaxUsages);
        Assert.Equal(0, result.UsedCount);
    }

    [Fact]
    public async Task CreatePromoCodeAsync_DuplicateCode_ThrowsException()
    {
        await _service.CreatePromoCodeAsync(new CreatePromoCodeRequest
        {
            Code = "DUPLICATE",
            DiscountPercent = 10,
            MaxUsages = 1,
            IsActive = true
        });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CreatePromoCodeAsync(new CreatePromoCodeRequest
            {
                Code = "duplicate",
                DiscountPercent = 10,
                MaxUsages = 1,
                IsActive = true
            }));
    }

    [Fact]
    public async Task GetPromoCodeByCodeAsync_CaseInsensitive_FindsPromoCode()
    {
        await _service.CreatePromoCodeAsync(new CreatePromoCodeRequest
        {
            Code = "SUMMER2024",
            DiscountPercent = 20,
            MaxUsages = 5,
            IsActive = true
        });

        var result = await _service.GetPromoCodeByCodeAsync("summer2024");

        Assert.NotNull(result);
        Assert.Equal("SUMMER2024", result.Code);
    }

    // --- Promo Code Validation Tests ---

    [Fact]
    public async Task ValidatePromoCodeAsync_ValidCode_ReturnsValid()
    {
        await _service.CreatePromoCodeAsync(new CreatePromoCodeRequest
        {
            Code = "VALID10",
            DiscountPercent = 10,
            MaxUsages = 100,
            ValidFrom = DateTime.UtcNow.AddDays(-1),
            ValidTo = DateTime.UtcNow.AddDays(1),
            IsActive = true
        });

        var result = await _service.ValidatePromoCodeAsync(new ValidatePromoCodeRequest
        {
            Code = "VALID10",
            OrderAmount = 100
        });

        Assert.True(result.IsValid);
        Assert.Equal(10, result.DiscountPercent);
        Assert.Equal(10, result.DiscountAmount);
        Assert.Equal(90, result.DiscountedAmount);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public async Task ValidatePromoCodeAsync_UnknownCode_ReturnsInvalid()
    {
        var result = await _service.ValidatePromoCodeAsync(new ValidatePromoCodeRequest
        {
            Code = "UNKNOWN",
            OrderAmount = 100
        });

        Assert.False(result.IsValid);
        Assert.Contains("не знайдено", result.ErrorMessage);
    }

    [Fact]
    public async Task ValidatePromoCodeAsync_ExpiredCode_ReturnsInvalid()
    {
        await _service.CreatePromoCodeAsync(new CreatePromoCodeRequest
        {
            Code = "EXPIRED",
            DiscountPercent = 10,
            MaxUsages = 100,
            ValidFrom = DateTime.UtcNow.AddDays(-10),
            ValidTo = DateTime.UtcNow.AddDays(-1),
            IsActive = true
        });

        var result = await _service.ValidatePromoCodeAsync(new ValidatePromoCodeRequest
        {
            Code = "EXPIRED",
            OrderAmount = 100
        });

        Assert.False(result.IsValid);
        Assert.Contains("закінчився", result.ErrorMessage);
    }

    [Fact]
    public async Task ValidatePromoCodeAsync_UsageLimitExceeded_ReturnsInvalid()
    {
        await _service.CreatePromoCodeAsync(new CreatePromoCodeRequest
        {
            Code = "LIMITED",
            DiscountPercent = 10,
            MaxUsages = 0,
            IsActive = true
        });

        var promo = await _dbContext.PromoCodes.FirstAsync(p => p.Code == "LIMITED");
        promo.UsedCount = promo.MaxUsages;
        await _dbContext.SaveChangesAsync();

        var result = await _service.ValidatePromoCodeAsync(new ValidatePromoCodeRequest
        {
            Code = "LIMITED",
            OrderAmount = 100
        });

        Assert.False(result.IsValid);
        Assert.Contains("вичерпано", result.ErrorMessage);
    }

    [Fact]
    public async Task ValidatePromoCodeAsync_InactiveCode_ReturnsInvalid()
    {
        await _service.CreatePromoCodeAsync(new CreatePromoCodeRequest
        {
            Code = "INACTIVE",
            DiscountPercent = 10,
            MaxUsages = 100,
            IsActive = false
        });

        var result = await _service.ValidatePromoCodeAsync(new ValidatePromoCodeRequest
        {
            Code = "INACTIVE",
            OrderAmount = 100
        });

        Assert.False(result.IsValid);
        Assert.Contains("деактивований", result.ErrorMessage);
    }

    [Fact]
    public async Task ValidatePromoCodeAsync_BelowMinOrderAmount_ReturnsInvalid()
    {
        await _service.CreateLoyaltyProgramAsync(new CreateLoyaltyProgramRequest
        {
            Name = "Мінімальна сума",
            Type = LoyaltyProgramTypeDto.PercentageDiscount,
            DiscountPercent = 10,
            MinOrderAmount = 50,
            IsActive = true
        });

        var program = await _service.GetAllLoyaltyProgramsAsync();
        await _service.CreatePromoCodeAsync(new CreatePromoCodeRequest
        {
            Code = "MIN50",
            LoyaltyProgramId = program.First().Id,
            DiscountPercent = 10,
            MaxUsages = 100,
            IsActive = true
        });

        var result = await _service.ValidatePromoCodeAsync(new ValidatePromoCodeRequest
        {
            Code = "MIN50",
            OrderAmount = 30
        });

        Assert.False(result.IsValid);
        Assert.Contains("Мінімальна сума", result.ErrorMessage);
    }

    // --- Discount Calculation Tests ---

    [Fact]
    public async Task CalculateDiscountAsync_PercentageDiscount_CalculatesCorrectly()
    {
        await _service.CreatePromoCodeAsync(new CreatePromoCodeRequest
        {
            Code = "PERC25",
            DiscountPercent = 25,
            MaxUsages = 100,
            IsActive = true
        });

        var result = await _service.CalculateDiscountAsync(new CalculateDiscountRequest
        {
            PromoCode = "PERC25",
            OrderAmount = 100
        });

        Assert.Equal(100, result.OriginalAmount);
        Assert.Equal(25, result.DiscountAmount);
        Assert.Equal(75, result.FinalAmount);
        Assert.Equal("PERC25", result.PromoCodeApplied);
    }

    [Fact]
    public async Task CalculateDiscountAsync_FixedDiscount_CalculatesCorrectly()
    {
        await _service.CreatePromoCodeAsync(new CreatePromoCodeRequest
        {
            Code = "FIXED10",
            DiscountAmount = 10,
            MaxUsages = 100,
            IsActive = true
        });

        var result = await _service.CalculateDiscountAsync(new CalculateDiscountRequest
        {
            PromoCode = "FIXED10",
            OrderAmount = 50
        });

        Assert.Equal(50, result.OriginalAmount);
        Assert.Equal(10, result.DiscountAmount);
        Assert.Equal(40, result.FinalAmount);
    }

    [Fact]
    public async Task CalculateDiscountAsync_FixedDiscount_NotBelowZero()
    {
        await _service.CreatePromoCodeAsync(new CreatePromoCodeRequest
        {
            Code = "BIGFIXED",
            DiscountAmount = 100,
            MaxUsages = 100,
            IsActive = true
        });

        var result = await _service.CalculateDiscountAsync(new CalculateDiscountRequest
        {
            PromoCode = "BIGFIXED",
            OrderAmount = 30
        });

        Assert.Equal(30, result.OriginalAmount);
        Assert.Equal(30, result.DiscountAmount);
        Assert.Equal(0, result.FinalAmount);
    }

    [Fact]
    public async Task CalculateDiscountAsync_NoPromoCode_ReturnsOriginalAmount()
    {
        var result = await _service.CalculateDiscountAsync(new CalculateDiscountRequest
        {
            OrderAmount = 50
        });

        Assert.Equal(50, result.OriginalAmount);
        Assert.Equal(0, result.DiscountAmount);
        Assert.Equal(50, result.FinalAmount);
        Assert.Null(result.PromoCodeApplied);
    }

    // --- User Loyalty Account Tests ---

    [Fact]
    public async Task AccruePointsAsync_AddsPointsAndRides()
    {
        await _service.AccruePointsAsync(_userId, 50, 5);

        var account = await _service.GetUserLoyaltyAccountAsync(_userId);
        Assert.NotNull(account);
        Assert.Equal(50, account.PointsBalance);
        Assert.Equal(5, account.CompletedRidesCount);
        Assert.Equal(_userId, account.UserId);
    }

    [Fact]
    public async Task AccruePointsAsync_AccumulatesOnMultipleCalls()
    {
        await _service.AccruePointsAsync(_userId, 30, 2);
        await _service.AccruePointsAsync(_userId, 20, 3);

        var account = await _service.GetUserLoyaltyAccountAsync(_userId);
        Assert.Equal(50, account.PointsBalance);
        Assert.Equal(5, account.CompletedRidesCount);
    }

    [Fact]
    public async Task GetUserLoyaltyAccountAsync_NonExistentUser_ReturnsNull()
    {
        var account = await _service.GetUserLoyaltyAccountAsync(Guid.NewGuid());
        Assert.Null(account);
    }

    // --- Summary Tests ---

    [Fact]
    public async Task GetLoyaltySummaryAsync_ReturnsCorrectCounts()
    {
        await _service.CreateLoyaltyProgramAsync(new CreateLoyaltyProgramRequest
        {
            Name = "Prog1",
            Type = LoyaltyProgramTypeDto.PercentageDiscount,
            DiscountPercent = 10,
            IsActive = true
        });
        await _service.CreateLoyaltyProgramAsync(new CreateLoyaltyProgramRequest
        {
            Name = "Prog2",
            Type = LoyaltyProgramTypeDto.PercentageDiscount,
            DiscountPercent = 20,
            IsActive = false
        });
        await _service.CreatePromoCodeAsync(new CreatePromoCodeRequest
        {
            Code = "PROMO1",
            DiscountPercent = 10,
            MaxUsages = 5,
            IsActive = true
        });

        // Set used count directly in DB
        var promoCode = await _dbContext.PromoCodes.FirstAsync(p => p.Code == "PROMO1");
        promoCode.UsedCount = 3;
        await _dbContext.SaveChangesAsync();

        var summary = await _service.GetLoyaltySummaryAsync();

        Assert.Equal(2, summary.TotalPrograms);
        Assert.Equal(1, summary.ActivePrograms);
        Assert.Equal(1, summary.TotalPromoCodes);
        Assert.Equal(1, summary.ActivePromoCodes);
        Assert.Equal(3, summary.TotalUsages);
    }

    // --- Purchase Integration Compatibility ---

    [Fact]
    public async Task CalculateDiscountAsync_NullPromoCode_DoesNotFail()
    {
        var result = await _service.CalculateDiscountAsync(new CalculateDiscountRequest
        {
            PromoCode = null,
            OrderAmount = 100
        });

        Assert.Equal(100, result.OriginalAmount);
        Assert.Equal(0, result.DiscountAmount);
        Assert.Equal(100, result.FinalAmount);
        Assert.Null(result.PromoCodeApplied);
    }

    [Fact]
    public async Task ValidatePromoCodeAsync_EmptyCode_ReturnsInvalid()
    {
        var result = await _service.ValidatePromoCodeAsync(new ValidatePromoCodeRequest
        {
            Code = "",
            OrderAmount = 100
        });

        Assert.False(result.IsValid);
        Assert.Contains("не знайдено", result.ErrorMessage);
    }
}