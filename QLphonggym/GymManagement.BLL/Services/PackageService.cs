using Microsoft.EntityFrameworkCore;
using GymManagement.Common.DTOs;
using GymManagement.DAL;
using GymManagement.DAL.Entities;

namespace GymManagement.BLL.Services;

public class PackageService : IPackageService
{
    private readonly GymDbContext _context;

    public PackageService(GymDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PackageDto>> GetAllPackagesAsync()
    {
        var packages = await _context.Packages
            .Select(p => new PackageDto
            {
                PackageId = p.PackageId,
                Name = p.Name,
                Description = p.Description,
                DurationInDays = p.DurationInDays,
                Price = p.Price,
                IsActive = p.IsActive
            })
            .ToListAsync();

        return packages;
    }

    public async Task<PackageDto?> GetPackageByIdAsync(int id)
    {
        var package = await _context.Packages
            .Where(p => p.PackageId == id)
            .Select(p => new PackageDto
            {
                PackageId = p.PackageId,
                Name = p.Name,
                Description = p.Description,
                DurationInDays = p.DurationInDays,
                Price = p.Price,
                IsActive = p.IsActive
            })
            .FirstOrDefaultAsync();

        return package;
    }

    public async Task<PackageDto> CreatePackageAsync(CreatePackageDto dto)
    {
        var package = new Package
        {
            Name = dto.Name,
            Description = dto.Description,
            DurationInDays = dto.DurationInDays,
            Price = dto.Price,
            IsActive = true
        };

        _context.Packages.Add(package);
        await _context.SaveChangesAsync();

        return new PackageDto
        {
            PackageId = package.PackageId,
            Name = package.Name,
            Description = package.Description,
            DurationInDays = package.DurationInDays,
            Price = package.Price,
            IsActive = package.IsActive
        };
    }

    public async Task<PackageDto?> UpdatePackageAsync(int id, UpdatePackageDto dto)
    {
        var package = await _context.Packages.FindAsync(id);
        if (package == null)
            return null;

        package.Name = dto.Name;
        package.Description = dto.Description;
        package.DurationInDays = dto.DurationInDays;
        package.Price = dto.Price;
        package.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        return new PackageDto
        {
            PackageId = package.PackageId,
            Name = package.Name,
            Description = package.Description,
            DurationInDays = package.DurationInDays,
            Price = package.Price,
            IsActive = package.IsActive
        };
    }

    public async Task<bool> DeletePackageAsync(int id)
    {
        var package = await _context.Packages.FindAsync(id);
        if (package == null)
            return false;

        _context.Packages.Remove(package);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<PackageDto>> GetActivePackagesAsync()
    {
        var packages = await _context.Packages
            .Where(p => p.IsActive)
            .Select(p => new PackageDto
            {
                PackageId = p.PackageId,
                Name = p.Name,
                Description = p.Description,
                DurationInDays = p.DurationInDays,
                Price = p.Price,
                IsActive = p.IsActive
            })
            .ToListAsync();

        return packages;
    }
}

