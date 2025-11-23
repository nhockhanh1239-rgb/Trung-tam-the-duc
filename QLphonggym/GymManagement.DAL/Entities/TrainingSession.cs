namespace GymManagement.DAL.Entities;

public class TrainingSession
{
    public int SessionId { get; set; }
    public int MemberId { get; set; }
    public int TrainerId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Status { get; set; } = "Booked"; // Booked, Completed, Cancelled
    public string? Notes { get; set; }
    public DateTime CreatedDate { get; set; }

    // Navigation properties
    public virtual Member Member { get; set; } = null!;
    public virtual Trainer Trainer { get; set; } = null!;
}

