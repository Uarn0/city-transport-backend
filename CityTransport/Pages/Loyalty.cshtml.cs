using CityTransport.DTOs.Loyalty;
using CityTransport.Entities;
using CityTransport.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityTransport.Pages;

[Authorize(Roles = UserRoles.AdminOnly)]
public class LoyaltyModel : PageModel
{
    private readonly ILoyaltyService _loyaltyService;
    private readonly ILogger<LoyaltyModel> _logger;

    public LoyaltyModel(ILoyaltyService loyaltyService, ILogger<LoyaltyModel> logger)
    {
        _loyaltyService = loyaltyService;
        _logger = logger;
    }

    public List<LoyaltyProgramDto> Programs { get; set; } = new();
    public List<PromoCodeDto> PromoCodes { get; set; } = new();
    public LoyaltyProgramSummaryDto Summary { get; set; } = new();

    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        try
        {
            Programs = await _loyaltyService.GetAllLoyaltyProgramsAsync();
            PromoCodes = await _loyaltyService.GetAllPromoCodesAsync();
            Summary = await _loyaltyService.GetLoyaltySummaryAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load loyalty data.");
            ErrorMessage = "Не вдалося завантажити дані програми лояльності.";
        }
    }

    public async Task<IActionResult> OnPostCreateProgramAsync([FromForm] CreateLoyaltyProgramRequest request)
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        try
        {
            await _loyaltyService.CreateLoyaltyProgramAsync(request);
            SuccessMessage = "Програму лояльності створено.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleProgramAsync([FromForm] Guid id, [FromForm] bool isActive)
    {
        try
        {
            await _loyaltyService.ToggleLoyaltyProgramAsync(id, isActive);
            SuccessMessage = isActive ? "Програму 활ізовано." : "Програму деактивовано.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCreatePromoCodeAsync([FromForm] CreatePromoCodeRequest request)
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        try
        {
            await _loyaltyService.CreatePromoCodeAsync(request);
            SuccessMessage = "Промокод створено.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostTogglePromoCodeAsync([FromForm] Guid id, [FromForm] bool isActive)
    {
        try
        {
            await _loyaltyService.TogglePromoCodeAsync(id, isActive);
            SuccessMessage = isActive ? "Промокод активовано." : "Промокод деактивовано.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        return RedirectToPage();
    }
}