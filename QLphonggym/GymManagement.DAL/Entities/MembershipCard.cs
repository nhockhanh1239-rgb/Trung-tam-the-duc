namespace GymManagement.DAL.Entities;

public class MembershipCard
{
    public int CardId { get; set; }
    public int MemberId { get; set; }
    public int PackageId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = "Active"; // Active, Expired, Frozen
    public DateTime CreatedDate { get; set; }

    // Navigation properties
    public virtual Member Member { get; set; } = null!;
    public virtual Package Package { get; set; } = null!;
    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}

