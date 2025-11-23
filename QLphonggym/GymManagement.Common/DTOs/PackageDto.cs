namespace GymManagement.Common.DTOs;

public class PackageDto
{
    public int PackageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationInDays { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}

public class CreatePackageDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationInDays { get; set; }
    public decimal Price { get; set; }
}

public class UpdatePackageDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationInDays { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}

