using GymManagement.Common.DTOs;

namespace GymManagement.BLL.Services;

public interface IPackageService
{
    Task<IEnumerable<PackageDto>> GetAllPackagesAsync();
    Task<PackageDto?> GetPackageByIdAsync(int id);
    Task<PackageDto> CreatePackageAsync(CreatePackageDto dto);
    Task<PackageDto?> UpdatePackageAsync(int id, UpdatePackageDto dto);
    Task<bool> DeletePackageAsync(int id);
    Task<IEnumerable<PackageDto>> GetActivePackagesAsync();
}

