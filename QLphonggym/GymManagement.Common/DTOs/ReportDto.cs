namespace GymManagement.Common.DTOs;

public class RevenueReportDto
{
    public decimal TotalRevenue { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalCardsSold { get; set; }
}

public class ExpiringMembershipDto
{
    public int CardId { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MemberEmail { get; set; } = string.Empty;
    public string MemberPhone { get; set; } = string.Empty;
    public DateTime EndDate { get; set; }
    public int DaysUntilExpiry { get; set; }
    public string PackageName { get; set; } = string.Empty;
}

