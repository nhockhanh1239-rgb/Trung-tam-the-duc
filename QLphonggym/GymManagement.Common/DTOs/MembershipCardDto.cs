namespace GymManagement.Common.DTOs;

public class MembershipCardDto
{
    public int CardId { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public int PackageId { get; set; }
    public string PackageName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}

public class CreateMembershipCardDto
{
    public int MemberId { get; set; }
    public int PackageId { get; set; }
    public DateTime StartDate { get; set; }
}

public class UpdateMembershipCardDto
{
    public string Status { get; set; } = string.Empty;
    public DateTime? EndDate { get; set; }
}

