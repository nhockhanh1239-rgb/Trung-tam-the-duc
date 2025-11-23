using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymManagement.DAL;

namespace QLphonggym.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TrainersController : ControllerBase
{
    private readonly GymDbContext _context;

    public TrainersController(GymDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trainer,Member")]
    public async Task<ActionResult<IEnumerable<object>>> GetAll()
    {
        var trainers = await _context.Trainers
            .Include(t => t.User)
            .Where(t => t.IsActive)
            .Select(t => new
            {
                trainerId = t.TrainerId,
                name = t.User.FullName ?? t.User.UserName ?? "",
                specialization = t.Specialization ?? "",
                experience = t.Experience ?? 0
            })
            .ToListAsync();

        return Ok(trainers);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<ActionResult<object>> GetById(int id)
    {
        var trainer = await _context.Trainers
            .Include(t => t.User)
            .Where(t => t.TrainerId == id && t.IsActive)
            .Select(t => new
            {
                trainerId = t.TrainerId,
                name = t.User.FullName ?? t.User.UserName ?? "",
                specialization = t.Specialization ?? "",
                experience = t.Experience ?? 0
            })
            .FirstOrDefaultAsync();

        if (trainer == null)
            return NotFound();

        return Ok(trainer);
    }
}

