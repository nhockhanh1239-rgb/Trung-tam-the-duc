using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GymManagement.BLL.Services;
using GymManagement.Common.DTOs;

namespace QLphonggym.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;
    private readonly ILogger<MembersController> _logger;

    public MembersController(IMemberService memberService, ILogger<MembersController> logger)
    {
        _memberService = memberService;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetAll()
    {
        var members = await _memberService.GetAllMembersAsync();
        return Ok(members);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<ActionResult<MemberDto>> GetById(int id)
    {
        var member = await _memberService.GetMemberByIdAsync(id);
        if (member == null)
            return NotFound();

        return Ok(member);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<MemberDto>> Create([FromBody] CreateMemberDto dto)
    {
        try
        {
            _logger.LogInformation("Bắt đầu tạo thành viên mới: {Phone}", dto.Phone);
            var member = await _memberService.CreateMemberAsync(dto);
            _logger.LogInformation("Tạo thành viên thành công: ID={Id}, Phone={Phone}", member.Id, member.Phone);
            return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Lỗi khi tạo thành viên: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi không mong đợi khi tạo thành viên");
            return StatusCode(500, new { message = $"Lỗi server: {ex.Message}" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<MemberDto>> Update(int id, [FromBody] UpdateMemberDto dto)
    {
        try
        {
            var member = await _memberService.UpdateMemberAsync(id, dto);
            if (member == null)
                return NotFound();

            return Ok(member);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _memberService.DeleteMemberAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpGet("active")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetActive()
    {
        var members = await _memberService.GetActiveMembersAsync();
        return Ok(members);
    }

    [HttpGet("active-memberships")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetWithActiveMemberships()
    {
        var members = await _memberService.GetMembersWithActiveMembershipsAsync();
        return Ok(members);
    }
}

