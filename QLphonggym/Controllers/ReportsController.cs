using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GymManagement.BLL.Services;
using GymManagement.Common.DTOs;

namespace QLphonggym.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("active-memberships")]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetMembersWithActiveMemberships()
    {
        var members = await _reportService.GetMembersWithActiveMembershipsAsync();
        return Ok(members);
    }

    [HttpGet("revenue")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<RevenueReportDto>> GetRevenue([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        var report = await _reportService.GetRevenueByDateRangeAsync(startDate, endDate);
        return Ok(report);
    }

    [HttpGet("expiring-memberships")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<ActionResult<IEnumerable<ExpiringMembershipDto>>> GetExpiringMemberships([FromQuery] int days = 7)
    {
        var expiringMemberships = await _reportService.GetExpiringMembershipsAsync(days);
        return Ok(expiringMemberships);
    }
}

