using GymManagement.Common.DTOs;

namespace GymManagement.BLL.Services;

public interface IReportService
{
    Task<IEnumerable<MemberDto>> GetMembersWithActiveMembershipsAsync();
    Task<RevenueReportDto> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<ExpiringMembershipDto>> GetExpiringMembershipsAsync(int days = 7);
}

