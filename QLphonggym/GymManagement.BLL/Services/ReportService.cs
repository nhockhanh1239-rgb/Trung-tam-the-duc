using Microsoft.EntityFrameworkCore;
using GymManagement.Common.DTOs;
using GymManagement.DAL;

namespace GymManagement.BLL.Services;

public class ReportService : IReportService
{
    private readonly GymDbContext _context;

    public ReportService(GymDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MemberDto>> GetMembersWithActiveMembershipsAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        
        var memberIds = await _context.MembershipCards
            .Where(mc => mc.Status == "Active" 
                && DateOnly.FromDateTime(mc.StartDate) <= today 
                && DateOnly.FromDateTime(mc.EndDate) >= today)
            .Select(mc => mc.MemberId)
            .Distinct()
            .ToListAsync();

        var members = await _context.Members
            .Where(m => memberIds.Contains(m.Id) && m.IsActive)
            .Select(m => new MemberDto
            {
                Id = m.Id,
                FullName = m.FullName,
                DateOfBirth = m.DateOfBirth,
                Gender = m.Gender,
                Phone = m.Phone,
                Email = m.Email,
                Address = m.Address,
                CreatedDate = m.CreatedDate,
                IsActive = m.IsActive
            })
            .ToListAsync();

        return members;
    }

    public async Task<RevenueReportDto> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var cards = await _context.MembershipCards
            .Include(mc => mc.Package)
            .Where(mc => mc.CreatedDate >= startDate && mc.CreatedDate <= endDate)
            .ToListAsync();

        var totalRevenue = cards.Sum(mc => mc.Package.Price);
        var totalCardsSold = cards.Count;

        return new RevenueReportDto
        {
            TotalRevenue = totalRevenue,
            StartDate = startDate,
            EndDate = endDate,
            TotalCardsSold = totalCardsSold
        };
    }

    public async Task<IEnumerable<ExpiringMembershipDto>> GetExpiringMembershipsAsync(int days = 7)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var expiryDate = today.AddDays(days);

        var expiringCards = await _context.MembershipCards
            .Include(mc => mc.Member)
            .Include(mc => mc.Package)
            .Where(mc => mc.Status == "Active"
                && DateOnly.FromDateTime(mc.EndDate) >= today
                && DateOnly.FromDateTime(mc.EndDate) <= expiryDate)
            .Select(mc => new ExpiringMembershipDto
            {
                CardId = mc.CardId,
                MemberId = mc.MemberId,
                MemberName = mc.Member.FullName,
                MemberEmail = mc.Member.Email ?? "",
                MemberPhone = mc.Member.Phone,
                EndDate = mc.EndDate,
                DaysUntilExpiry = (DateOnly.FromDateTime(mc.EndDate).DayNumber - today.DayNumber),
                PackageName = mc.Package.Name
            })
            .OrderBy(dto => dto.EndDate)
            .ToListAsync();

        return expiringCards;
    }
}

