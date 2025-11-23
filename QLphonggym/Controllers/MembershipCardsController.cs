using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using GymManagement.BLL.Services;
using GymManagement.Common.DTOs;

namespace QLphonggym.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MembershipCardsController : ControllerBase
{
    private readonly IMembershipCardService _cardService;
    private readonly ILogger<MembershipCardsController> _logger;

    public MembershipCardsController(IMembershipCardService cardService, ILogger<MembershipCardsController> logger)
    {
        _cardService = cardService;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<MembershipCardDto>>> GetAll()
    {
        var cards = await _cardService.GetAllCardsAsync();
        return Ok(cards);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<MembershipCardDto>> GetById(int id)
    {
        var card = await _cardService.GetCardByIdAsync(id);
        if (card == null)
            return NotFound();

        return Ok(card);
    }

    [HttpGet("member/{memberId}")]
    [Authorize(Roles = "Admin,Member")]
    public async Task<ActionResult<IEnumerable<MembershipCardDto>>> GetByMemberId(int memberId)
    {
        var cards = await _cardService.GetCardsByMemberIdAsync(memberId);
        return Ok(cards);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<MembershipCardDto>> Create([FromBody] CreateMembershipCardDto dto)
    {
        try
        {
            _logger.LogInformation("Bắt đầu tạo thẻ thành viên: MemberId={MemberId}, PackageId={PackageId}, StartDate={StartDate}", 
                dto.MemberId, dto.PackageId, dto.StartDate);
            
            // Validate dữ liệu đầu vào
            if (dto.MemberId <= 0)
            {
                _logger.LogWarning("MemberId không hợp lệ: {MemberId}", dto.MemberId);
                return BadRequest(new { message = "MemberId không hợp lệ" });
            }
            
            if (dto.PackageId <= 0)
            {
                _logger.LogWarning("PackageId không hợp lệ: {PackageId}", dto.PackageId);
                return BadRequest(new { message = "PackageId không hợp lệ" });
            }
            
            if (dto.StartDate == default(DateTime))
            {
                _logger.LogWarning("StartDate không hợp lệ: {StartDate}", dto.StartDate);
                return BadRequest(new { message = "Ngày bắt đầu không hợp lệ" });
            }
            
            var card = await _cardService.CreateCardAsync(dto);
            _logger.LogInformation("Tạo thẻ thành công: CardId={CardId}", card.CardId);
            return CreatedAtAction(nameof(GetById), new { id = card.CardId }, card);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Lỗi ArgumentException khi tạo thẻ: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi không xác định khi tạo thẻ: {Message}", ex.Message);
            return StatusCode(500, new { message = $"Lỗi khi tạo thẻ: {ex.Message}" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<MembershipCardDto>> Update(int id, [FromBody] UpdateMembershipCardDto dto)
    {
        var card = await _cardService.UpdateCardAsync(id, dto);
        if (card == null)
            return NotFound();

        return Ok(card);
    }

    [HttpPost("{id}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var result = await _cardService.DeactivateCardAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}

