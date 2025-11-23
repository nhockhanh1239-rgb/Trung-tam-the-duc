namespace GymManagement.DAL.Entities;

public class Member
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool IsActive { get; set; }

    // Navigation properties
    public virtual ICollection<MembershipCard> MembershipCards { get; set; } = new List<MembershipCard>();
    public virtual ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();
    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}

