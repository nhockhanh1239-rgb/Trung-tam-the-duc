using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using GymManagement.BLL.Services;
using GymManagement.Common.DTOs;
using GymManagement.DAL;

namespace QLphonggym.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TrainingSessionsController : ControllerBase
{
    private readonly ITrainingSessionService _sessionService;
    private readonly GymDbContext _context;

    public TrainingSessionsController(ITrainingSessionService sessionService, GymDbContext context)
    {
        _sessionService = sessionService;
        _context = context;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trainer,Member")]
    public async Task<ActionResult<IEnumerable<TrainingSessionDto>>> GetAll()
    {
        // Admin: xem tất cả buổi tập đã được chấp nhận
        // Trainer: xem buổi tập đã được chấp nhận của mình
        // Member: xem buổi tập đã được chấp nhận của mình
        
        var role = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
        
        if (role == "Trainer")
        {
            // Lấy trainerId từ JWT token
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
                return Unauthorized();

            var trainer = await _context.Trainers
                .Include(t => t.User)
                .Where(t => t.User.UserName == username && t.IsActive)
                .Select(t => new { t.TrainerId })
                .FirstOrDefaultAsync();

            if (trainer == null)
                return NotFound(new { message = "Không tìm thấy thông tin huấn luyện viên" });

            var sessions = await _sessionService.GetSessionsByTrainerIdAsync(trainer.TrainerId);
            return Ok(sessions.Where(s => s.Status == "Accepted"));
        }
        else if (role == "Member")
        {
            // Lấy memberId từ username (số điện thoại)
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
                return Unauthorized();

            var member = await _context.Members
                .Where(m => m.Phone == username)
                .Select(m => new { m.Id })
                .FirstOrDefaultAsync();

            if (member == null)
                return NotFound(new { message = "Không tìm thấy thông tin thành viên" });

            var sessions = await _sessionService.GetSessionsByMemberIdAsync(member.Id);
            return Ok(sessions.Where(s => s.Status == "Accepted"));
        }
        else // Admin
        {
            var sessions = await _sessionService.GetAllSessionsAsync();
            return Ok(sessions);
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Trainer,Member")]
    public async Task<ActionResult<TrainingSessionDto>> GetById(int id)
    {
        var session = await _sessionService.GetSessionByIdAsync(id);
        if (session == null)
            return NotFound();

        return Ok(session);
    }

    [HttpGet("member/{memberId}")]
    [Authorize(Roles = "Admin,Trainer,Member")]
    public async Task<ActionResult<IEnumerable<TrainingSessionDto>>> GetByMemberId(int memberId)
    {
        var sessions = await _sessionService.GetSessionsByMemberIdAsync(memberId);
        return Ok(sessions);
    }

    [HttpGet("trainer/{trainerId}")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<ActionResult<IEnumerable<TrainingSessionDto>>> GetByTrainerId(int trainerId)
    {
        var sessions = await _sessionService.GetSessionsByTrainerIdAsync(trainerId);
        return Ok(sessions);
    }

    [HttpGet("trainer/pending")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<ActionResult<IEnumerable<TrainingSessionDto>>> GetPendingSessions()
    {
        // Lấy trainerId từ JWT token
        var username = User.Identity?.Name;
        if (string.IsNullOrEmpty(username))
            return Unauthorized();

        var trainer = await _context.Trainers
            .Include(t => t.User)
            .Where(t => t.User.UserName == username && t.IsActive)
            .Select(t => new { t.TrainerId })
            .FirstOrDefaultAsync();

        if (trainer == null)
            return NotFound(new { message = "Không tìm thấy thông tin huấn luyện viên" });

        var sessions = await _sessionService.GetPendingSessionsByTrainerIdAsync(trainer.TrainerId);
        return Ok(sessions);
    }

    [HttpGet("trainer/{trainerId}/pending")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<TrainingSessionDto>>> GetPendingByTrainerId(int trainerId)
    {
        var sessions = await _sessionService.GetPendingSessionsByTrainerIdAsync(trainerId);
        return Ok(sessions);
    }

    [HttpGet("member/current")]
    [Authorize(Roles = "Member")]
    public async Task<ActionResult<object>> GetCurrentMemberId()
    {
        try
        {
            // Lấy username từ JWT token
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
                return BadRequest(new { message = "Không tìm thấy thông tin đăng nhập" });

            // Tìm member ID từ username (username = số điện thoại)
            var member = await _context.Members
                .Where(m => m.Phone == username)
                .Select(m => new { m.Id })
                .FirstOrDefaultAsync();

            if (member == null)
                return NotFound(new { message = $"Không tìm thấy thành viên với số điện thoại: {username}" });

            return Ok(new { memberId = member.Id });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"Lỗi khi lấy thông tin thành viên: {ex.Message}" });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Member")]
    public async Task<ActionResult<TrainingSessionDto>> Create([FromBody] CreateTrainingSessionDto dto)
    {
        try
        {
            var role = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            
            // Nếu là Member, tự động lấy memberId từ username
            if (role == "Member")
            {
                var username = User.Identity?.Name;
                if (string.IsNullOrEmpty(username))
                    return Unauthorized();

                var member = await _context.Members
                    .Where(m => m.Phone == username)
                    .Select(m => new { m.Id })
                    .FirstOrDefaultAsync();

                if (member == null)
                    return NotFound(new { message = "Không tìm thấy thông tin thành viên" });

                dto.MemberId = member.Id;
            }

            var session = await _sessionService.CreateSessionAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = session.SessionId }, session);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<ActionResult<TrainingSessionDto>> Update(int id, [FromBody] UpdateTrainingSessionDto dto)
    {
        try
        {
            var session = await _sessionService.UpdateSessionAsync(id, dto);
            if (session == null)
                return NotFound();

            return Ok(session);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/accept")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<ActionResult<TrainingSessionDto>> AcceptSession(int id)
    {
        try
        {
            var session = await _sessionService.AcceptSessionAsync(id);
            if (session == null)
                return NotFound();

            return Ok(session);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _sessionService.DeleteSessionAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}

