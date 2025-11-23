using Microsoft.AspNetCore.Identity;

namespace GymManagement.DAL.Entities;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }

    // Navigation properties
    public virtual Trainer? Trainer { get; set; }
}

