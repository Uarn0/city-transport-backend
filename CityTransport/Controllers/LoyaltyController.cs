using CityTransport.DTOs.Loyalty;
using CityTransport.Entities;
using CityTransport.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CityTransport.Controllers;

[ApiController]
[Route("api/v1/loyalty")]
public class LoyaltyController : ControllerBase
{
    private readonly ILoyaltyService _loyaltyService;
    private readonly ILogger<LoyaltyController> _logger;

    public LoyaltyController(ILoyaltyService loyaltyService, ILogger<LoyaltyController> logger)
    {
        _loyaltyService = loyaltyService;
        _logger = logger;
    }

    [HttpGet("programs")]
    [Authorize(Roles = UserRoles.AdminOnly)]
    [ProducesResponseType(typeof(List<LoyaltyProgramDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetPrograms([FromQuery] bool activeOnly = false)
    {
        var programs = await _loyaltyService.GetAllLoyaltyProgramsAsync(activeOnly);
        return Ok(programs);
    }

    [HttpGet("programs/{id}")]
    [Authorize(Roles = UserRoles.AdminOnly)]
    [ProducesResponseType(typeof(LoyaltyProgramDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetProgram(Guid id)
    {
        var program = await _loyaltyService.GetLoyaltyProgramByIdAsync(id);
        if (program == null) return NotFound();
        return Ok(program);
    }

    [HttpPost("programs")]
    [Authorize(Roles = UserRoles.AdminOnly)]
    [ProducesResponseType(typeof(LoyaltyProgramDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateProgram([FromBody] CreateLoyaltyProgramRequest request)
    {
        try
        {
            var program = await _loyaltyService.CreateLoyaltyProgramAsync(request);
            return CreatedAtAction(nameof(GetProgram), new { id = program.Id }, program);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("programs/{id}")]
    [Authorize(Roles = UserRoles.AdminOnly)]
    [ProducesResponseType(typeof(LoyaltyProgramDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateProgram(Guid id, [FromBody] UpdateLoyaltyProgramRequest request)
    {
        try
        {
            var program = await _loyaltyService.UpdateLoyaltyProgramAsync(id, request);
            if (program == null) return NotFound();
            return Ok(program);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("programs/{id}")]
    [Authorize(Roles = UserRoles.AdminOnly)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteProgram(Guid id)
    {
        var deleted = await _loyaltyService.DeleteLoyaltyProgramAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    [HttpPatch("programs/{id}/toggle")]
    [Authorize(Roles = UserRoles.AdminOnly)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ToggleProgram(Guid id, [FromQuery] bool isActive)
    {
        var toggled = await _loyaltyService.ToggleLoyaltyProgramAsync(id, isActive);
        if (!toggled) return NotFound();
        return Ok(new { id, isActive });
    }

    // --- Carrier/Admin: Promo Code CRUD ---

    [HttpGet("promocodes")]
    [Authorize(Roles = UserRoles.AdminOnly)]
    [ProducesResponseType(typeof(List<PromoCodeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetPromoCodes([FromQuery] bool activeOnly = false)
    {
        var codes = await _loyaltyService.GetAllPromoCodesAsync(activeOnly);
        return Ok(codes);
    }

    [HttpGet("promocodes/{id}")]
    [Authorize(Roles = UserRoles.AdminOnly)]
    [ProducesResponseType(typeof(PromoCodeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetPromoCode(Guid id)
    {
        var code = await _loyaltyService.GetPromoCodeByIdAsync(id);
        if (code == null) return NotFound();
        return Ok(code);
    }

    [HttpPost("promocodes")]
    [Authorize(Roles = UserRoles.AdminOnly)]
    [ProducesResponseType(typeof(PromoCodeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreatePromoCode([FromBody] CreatePromoCodeRequest request)
    {
        try
        {
            var code = await _loyaltyService.CreatePromoCodeAsync(request);
            return CreatedAtAction(nameof(GetPromoCode), new { id = code.Id }, code);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("promocodes/{id}")]
    [Authorize(Roles = UserRoles.AdminOnly)]
    [ProducesResponseType(typeof(PromoCodeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdatePromoCode(Guid id, [FromBody] CreatePromoCodeRequest request)
    {
        try
        {
            var code = await _loyaltyService.UpdatePromoCodeAsync(id, request);
            if (code == null) return NotFound();
            return Ok(code);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("promocodes/{id}")]
    [Authorize(Roles = UserRoles.AdminOnly)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeletePromoCode(Guid id)
    {
        var deleted = await _loyaltyService.DeletePromoCodeAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    [HttpPatch("promocodes/{id}/toggle")]
    [Authorize(Roles = UserRoles.AdminOnly)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TogglePromoCode(Guid id, [FromQuery] bool isActive)
    {
        var toggled = await _loyaltyService.TogglePromoCodeAsync(id, isActive);
        if (!toggled) return NotFound();
        return Ok(new { id, isActive });
    }

    // --- Passenger/Public endpoints ---

    [HttpPost("validate-promo")]
    [Authorize(Roles = UserRoles.PassengerOrAdmin)]
    [ProducesResponseType(typeof(ValidatePromoCodeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ValidatePromoCode([FromBody] ValidatePromoCodeRequest request)
    {
        var result = await _loyaltyService.ValidatePromoCodeAsync(request);
        if (!result.IsValid)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpPost("calculate-discount")]
    [Authorize(Roles = UserRoles.PassengerOrAdmin)]
    [ProducesResponseType(typeof(CalculateDiscountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CalculateDiscount([FromBody] CalculateDiscountRequest request)
    {
        var result = await _loyaltyService.CalculateDiscountAsync(request);
        return Ok(result);
    }

    [HttpGet("active")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<LoyaltyProgramDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActivePrograms()
    {
        var programs = await _loyaltyService.GetAllLoyaltyProgramsAsync(activeOnly: true);
        return Ok(programs);
    }

    [HttpGet("my")]
    [Authorize(Roles = UserRoles.PassengerOrAdmin)]
    [ProducesResponseType(typeof(UserLoyaltyAccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyLoyaltyAccount()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { message = "Не вдалося визначити користувача." });

        var account = await _loyaltyService.GetUserLoyaltyAccountAsync(userId);
        if (account == null) return NotFound();
        return Ok(account);
    }

    [HttpGet("summary")]
    [Authorize(Roles = UserRoles.AdminOnly)]
    [ProducesResponseType(typeof(LoyaltyProgramSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetSummary()
    {
        var summary = await _loyaltyService.GetLoyaltySummaryAsync();
        return Ok(summary);
    }
}