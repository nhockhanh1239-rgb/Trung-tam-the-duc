using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GymManagement.BLL.Services;
using GymManagement.Common.DTOs;

namespace QLphonggym.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PackagesController : ControllerBase
{
    private readonly IPackageService _packageService;

    public PackagesController(IPackageService packageService)
    {
        _packageService = packageService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<PackageDto>>> GetAll()
    {
        var packages = await _packageService.GetAllPackagesAsync();
        return Ok(packages);
    }

    [HttpGet("active")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<PackageDto>>> GetActive()
    {
        var packages = await _packageService.GetActivePackagesAsync();
        return Ok(packages);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<PackageDto>> GetById(int id)
    {
        var package = await _packageService.GetPackageByIdAsync(id);
        if (package == null)
            return NotFound();

        return Ok(package);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PackageDto>> Create([FromBody] CreatePackageDto dto)
    {
        var package = await _packageService.CreatePackageAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = package.PackageId }, package);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PackageDto>> Update(int id, [FromBody] UpdatePackageDto dto)
    {
        var package = await _packageService.UpdatePackageAsync(id, dto);
        if (package == null)
            return NotFound();

        return Ok(package);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _packageService.DeletePackageAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}

