namespace GymManagement.DAL.Entities;

public class Package
{
    public int PackageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationInDays { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }

    // Navigation properties
    public virtual ICollection<MembershipCard> MembershipCards { get; set; } = new List<MembershipCard>();
}

