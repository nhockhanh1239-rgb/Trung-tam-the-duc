namespace GymManagement.DAL.Entities;

public class Attendance
{
    public int AttendanceId { get; set; }
    public int MemberId { get; set; }
    public int? CardId { get; set; }
    public DateTime CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public DateTime CreatedDate { get; set; }

    // Navigation properties
    public virtual Member Member { get; set; } = null!;
    public virtual MembershipCard? MembershipCard { get; set; }
}

