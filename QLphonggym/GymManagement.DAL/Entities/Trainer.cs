namespace GymManagement.DAL.Entities;

public class Trainer
{
    public int TrainerId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    public int? Experience { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }

    // Navigation properties
    public virtual ApplicationUser User { get; set; } = null!;
    public virtual ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();
}

