using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GymManagement.BLL.Services;
using GymManagement.Common.DTOs;

namespace QLphonggym.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;
    private readonly ILogger<AttendanceController> _logger;

    public AttendanceController(IAttendanceService attendanceService, ILogger<AttendanceController> logger)
    {
        _attendanceService = attendanceService;
        _logger = logger;
    }

    [HttpPost("checkin")]
    [Authorize(Roles = "Admin,Member")]
    public async Task<ActionResult<AttendanceDto>> CheckIn([FromBody] CheckInDto dto)
    {
        // Log raw request để debug
        _logger.LogInformation("=== CheckIn Request Received ===");
        _logger.LogInformation("DTO is null: {IsNull}", dto == null);
        
        if (dto != null)
        {
            _logger.LogInformation("DTO.Username: '{Username}'", dto.Username ?? "NULL");
            _logger.LogInformation("DTO.Username length: {Length}", dto.Username?.Length ?? 0);
        }
        else
        {
            _logger.LogWarning("CheckIn: DTO is null - Model binding failed!");
            return BadRequest(new { message = "Dữ liệu không hợp lệ. Vui lòng kiểm tra lại." });
        }

        // Validate DTO
        if (string.IsNullOrWhiteSpace(dto.Username))
        {
            _logger.LogWarning("CheckIn: Username is null or empty");
            return BadRequest(new { message = "Vui lòng nhập tài khoản (số điện thoại)" });
        }

        _logger.LogInformation("CheckIn: Processing for username: '{Username}'", dto.Username);

        try
        {
            var attendance = await _attendanceService.CheckInAsync(dto);
            _logger.LogInformation("CheckIn: Success for username: '{Username}', Member: {MemberName}", dto.Username, attendance.MemberName);
            return Ok(attendance);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "CheckIn: ArgumentException for username: '{Username}'", dto.Username);
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "CheckIn: InvalidOperationException for username: '{Username}'", dto.Username);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CheckIn: Unexpected exception for username: '{Username}'", dto.Username);
            return BadRequest(new { message = $"Lỗi không mong đợi: {ex.Message}" });
        }
    }

    [HttpPost("checkout")]
    [Authorize(Roles = "Admin,Member")]
    public async Task<ActionResult<AttendanceDto>> CheckOut([FromBody] CheckOutDto dto)
    {
        try
        {
            var attendance = await _attendanceService.CheckOutAsync(dto);
            if (attendance == null)
                return BadRequest(new { message = "Không tìm thấy bản ghi điểm danh mở" });

            return Ok(attendance);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetAll()
    {
        var attendances = await _attendanceService.GetAllAttendanceAsync();
        return Ok(attendances);
    }

    [HttpGet("member/{memberId}")]
    [Authorize(Roles = "Admin,Member")]
    public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetByMemberId(int memberId)
    {
        var attendances = await _attendanceService.GetAttendanceByMemberIdAsync(memberId);
        return Ok(attendances);
    }

    [HttpGet("daterange")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        var attendances = await _attendanceService.GetAttendanceByDateRangeAsync(startDate, endDate);
        return Ok(attendances);
    }
}

