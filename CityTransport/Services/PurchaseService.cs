using CityTransport.Data;
using CityTransport.DTOs.Purchases;
using CityTransport.DTOs.Loyalty;
using CityTransport.Entities;
using CityTransport.Services.Payments;
using Microsoft.EntityFrameworkCore;

namespace CityTransport.Services;

public class PurchaseService : IPurchaseService
{
    private readonly AppDbContext _context;
    private readonly IPaymentGateway _paymentGateway;
    private readonly ILoyaltyService _loyaltyService;

    public PurchaseService(AppDbContext context, IPaymentGateway paymentGateway, ILoyaltyService loyaltyService)
    {
        _context = context;
        _paymentGateway = paymentGateway;
        _loyaltyService = loyaltyService;
    }

    public PurchaseService(AppDbContext context) : this(context, new MonobankPaymentGateway(), new LoyaltyService(context))
    {
    }

    public async Task<CreatePurchaseResponseDto> CreatePurchaseAsync(CreatePurchaseRequestDto request, Guid userId)
    {
        // does tariff exist in the database
        var tariff = await _context.Tariffs
            .Include(t => t.Routes)
            .FirstOrDefaultAsync(t => t.Id == request.TariffId)
            ?? throw new KeyNotFoundException($"Тариф з ID '{request.TariffId}' не знайдено.");

        if (!tariff.IsActive)
        {
            throw new InvalidOperationException($"Тариф '{tariff.Name}' неактивний.");
        }

        //  Check if the route exists in the database (if provided)
        if (request.RouteId.HasValue)
        {
            var routeExists = await _context.Routes.AnyAsync(r => r.Id == request.RouteId.Value);
            if (!routeExists)
            {
                throw new KeyNotFoundException($"Маршрут з ID '{request.RouteId.Value}' не знайдено.");
            }

            // if the tariff has associated routes, check if the provided route is valid for this tariff
            if (tariff.Routes.Any() && !tariff.Routes.Any(r => r.Id == request.RouteId.Value))
            {
                throw new InvalidOperationException($"Тариф '{tariff.Name}' не діє на обраний маршрут.");
            }
        }

        var baseAmount = tariff.Price * request.Quantity;
        decimal discountAmount = 0m;
        string? appliedPromoCode = null;

        // Apply promo code discount if provided
        if (!string.IsNullOrWhiteSpace(request.PromoCode))
        {
            var calcResult = await _loyaltyService.CalculateDiscountAsync(new CalculateDiscountRequest
            {
                PromoCode = request.PromoCode,
                OrderAmount = baseAmount
            });

            if (calcResult.DiscountAmount > 0)
            {
                discountAmount = calcResult.DiscountAmount;
                appliedPromoCode = calcResult.PromoCodeApplied;
            }
        }

        var totalAmount = Math.Max(0, baseAmount - discountAmount);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TariffId = request.TariffId,
            RouteId = request.RouteId,
            Quantity = request.Quantity,
            OriginalAmount = baseAmount,
            DiscountAmount = discountAmount,
            TotalAmount = totalAmount,
            AppliedPromoCode = appliedPromoCode,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Generate payment URL via payment gateway dependency
        var paymentUrl = await _paymentGateway.CreatePaymentSessionAsync(order);

        //ResponseDto
        return new CreatePurchaseResponseDto
        {
            OrderId = order.Id,
            PaymentUrl = paymentUrl,
            TotalAmount = order.TotalAmount,
            Status = order.Status.ToString(),
            CreatedAt = order.CreatedAt
        };
    }
}