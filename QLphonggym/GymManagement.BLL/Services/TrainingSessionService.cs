using Microsoft.EntityFrameworkCore;
using GymManagement.Common.DTOs;
using GymManagement.DAL;
using GymManagement.DAL.Entities;

namespace GymManagement.BLL.Services;

public class TrainingSessionService : ITrainingSessionService
{
    private readonly GymDbContext _context;

    public TrainingSessionService(GymDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TrainingSessionDto>> GetAllSessionsAsync()
    {
        // Chỉ hiển thị các buổi tập đã được trainer chấp nhận (Status = "Accepted")
        var sessions = await _context.TrainingSessions
            .Include(ts => ts.Member)
            .Include(ts => ts.Trainer)
                .ThenInclude(t => t.User)
            .Where(ts => ts.Status == "Accepted") // Chỉ lấy các session đã được chấp nhận
            .Select(ts => new TrainingSessionDto
            {
                SessionId = ts.SessionId,
                MemberId = ts.MemberId,
                MemberName = ts.Member.FullName,
                TrainerId = ts.TrainerId,
                TrainerName = ts.Trainer.User.FullName ?? ts.Trainer.User.UserName ?? "",
                StartTime = ts.StartTime,
                EndTime = ts.EndTime,
                Status = ts.Status,
                Notes = ts.Notes,
                CreatedDate = ts.CreatedDate
            })
            .OrderBy(ts => ts.StartTime)
            .ToListAsync();

        return sessions;
    }

    public async Task<TrainingSessionDto?> GetSessionByIdAsync(int id)
    {
        var session = await _context.TrainingSessions
            .Include(ts => ts.Member)
            .Include(ts => ts.Trainer)
                .ThenInclude(t => t.User)
            .Where(ts => ts.SessionId == id)
            .Select(ts => new TrainingSessionDto
            {
                SessionId = ts.SessionId,
                MemberId = ts.MemberId,
                MemberName = ts.Member.FullName,
                TrainerId = ts.TrainerId,
                TrainerName = ts.Trainer.User.FullName ?? ts.Trainer.User.UserName ?? "",
                StartTime = ts.StartTime,
                EndTime = ts.EndTime,
                Status = ts.Status,
                Notes = ts.Notes,
                CreatedDate = ts.CreatedDate
            })
            .FirstOrDefaultAsync();

        return session;
    }

    public async Task<IEnumerable<TrainingSessionDto>> GetSessionsByMemberIdAsync(int memberId)
    {
        var sessions = await _context.TrainingSessions
            .Include(ts => ts.Member)
            .Include(ts => ts.Trainer)
                .ThenInclude(t => t.User)
            .Where(ts => ts.MemberId == memberId)
            .Select(ts => new TrainingSessionDto
            {
                SessionId = ts.SessionId,
                MemberId = ts.MemberId,
                MemberName = ts.Member.FullName,
                TrainerId = ts.TrainerId,
                TrainerName = ts.Trainer.User.FullName ?? ts.Trainer.User.UserName ?? "",
                StartTime = ts.StartTime,
                EndTime = ts.EndTime,
                Status = ts.Status,
                Notes = ts.Notes,
                CreatedDate = ts.CreatedDate
            })
            .ToListAsync();

        return sessions;
    }

    public async Task<IEnumerable<TrainingSessionDto>> GetSessionsByTrainerIdAsync(int trainerId)
    {
        var sessions = await _context.TrainingSessions
            .Include(ts => ts.Member)
            .Include(ts => ts.Trainer)
                .ThenInclude(t => t.User)
            .Where(ts => ts.TrainerId == trainerId)
            .Select(ts => new TrainingSessionDto
            {
                SessionId = ts.SessionId,
                MemberId = ts.MemberId,
                MemberName = ts.Member.FullName,
                TrainerId = ts.TrainerId,
                TrainerName = ts.Trainer.User.FullName ?? ts.Trainer.User.UserName ?? "",
                StartTime = ts.StartTime,
                EndTime = ts.EndTime,
                Status = ts.Status,
                Notes = ts.Notes,
                CreatedDate = ts.CreatedDate
            })
            .OrderBy(ts => ts.StartTime)
            .ToListAsync();

        return sessions;
    }

    public async Task<IEnumerable<TrainingSessionDto>> GetPendingSessionsByTrainerIdAsync(int trainerId)
    {
        // Lấy danh sách buổi tập đang chờ trainer chấp nhận (Status = "Pending")
        var sessions = await _context.TrainingSessions
            .Include(ts => ts.Member)
            .Include(ts => ts.Trainer)
                .ThenInclude(t => t.User)
            .Where(ts => ts.TrainerId == trainerId && ts.Status == "Pending")
            .Select(ts => new TrainingSessionDto
            {
                SessionId = ts.SessionId,
                MemberId = ts.MemberId,
                MemberName = ts.Member.FullName,
                TrainerId = ts.TrainerId,
                TrainerName = ts.Trainer.User.FullName ?? ts.Trainer.User.UserName ?? "",
                StartTime = ts.StartTime,
                EndTime = ts.EndTime,
                Status = ts.Status,
                Notes = ts.Notes,
                CreatedDate = ts.CreatedDate
            })
            .OrderBy(ts => ts.StartTime)
            .ToListAsync();

        return sessions;
    }

    public async Task<TrainingSessionDto> CreateSessionAsync(CreateTrainingSessionDto dto)
    {
        // Validate trainer availability
        var isAvailable = await IsTrainerAvailableAsync(dto.TrainerId, dto.StartTime, dto.EndTime);
        if (!isAvailable)
            throw new InvalidOperationException("Trainer is not available during the requested time slot");

        var member = await _context.Members.FindAsync(dto.MemberId);
        if (member == null)
            throw new ArgumentException("Member not found");

        var trainer = await _context.Trainers
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TrainerId == dto.TrainerId);
        if (trainer == null)
            throw new ArgumentException("Trainer not found");

        var session = new TrainingSession
        {
            MemberId = dto.MemberId,
            TrainerId = dto.TrainerId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Status = "Pending", // Khi member đăng ký, status là "Pending" chờ trainer chấp nhận
            Notes = dto.Notes,
            CreatedDate = DateTime.UtcNow
        };

        _context.TrainingSessions.Add(session);
        await _context.SaveChangesAsync();

        return new TrainingSessionDto
        {
            SessionId = session.SessionId,
            MemberId = session.MemberId,
            MemberName = member.FullName,
            TrainerId = session.TrainerId,
            TrainerName = trainer.User.FullName ?? trainer.User.UserName ?? "",
            StartTime = session.StartTime,
            EndTime = session.EndTime,
            Status = session.Status,
            Notes = session.Notes,
            CreatedDate = session.CreatedDate
        };
    }

    public async Task<TrainingSessionDto?> UpdateSessionAsync(int id, UpdateTrainingSessionDto dto)
    {
        var session = await _context.TrainingSessions
            .Include(ts => ts.Member)
            .Include(ts => ts.Trainer)
                .ThenInclude(t => t.User)
            .FirstOrDefaultAsync(ts => ts.SessionId == id);

        if (session == null)
            return null;

        // Validate trainer availability if time changed
        if (session.StartTime != dto.StartTime || session.EndTime != dto.EndTime)
        {
            var isAvailable = await IsTrainerAvailableAsync(session.TrainerId, dto.StartTime, dto.EndTime, id);
            if (!isAvailable)
                throw new InvalidOperationException("Trainer is not available during the requested time slot");
        }

        session.StartTime = dto.StartTime;
        session.EndTime = dto.EndTime;
        session.Status = dto.Status;
        session.Notes = dto.Notes;

        await _context.SaveChangesAsync();

        return new TrainingSessionDto
        {
            SessionId = session.SessionId,
            MemberId = session.MemberId,
            MemberName = session.Member.FullName,
            TrainerId = session.TrainerId,
            TrainerName = session.Trainer.User.FullName ?? session.Trainer.User.UserName ?? "",
            StartTime = session.StartTime,
            EndTime = session.EndTime,
            Status = session.Status,
            Notes = session.Notes,
            CreatedDate = session.CreatedDate
        };
    }

    public async Task<TrainingSessionDto?> AcceptSessionAsync(int id)
    {
        var session = await _context.TrainingSessions
            .Include(ts => ts.Member)
            .Include(ts => ts.Trainer)
                .ThenInclude(t => t.User)
            .FirstOrDefaultAsync(ts => ts.SessionId == id);

        if (session == null)
            return null;

        // Chỉ có thể chấp nhận session có status "Pending"
        if (session.Status != "Pending")
            throw new InvalidOperationException("Chỉ có thể chấp nhận buổi tập đang ở trạng thái chờ xác nhận");

        // Kiểm tra trainer có available không
        var isAvailable = await IsTrainerAvailableAsync(session.TrainerId, session.StartTime, session.EndTime, id);
        if (!isAvailable)
            throw new InvalidOperationException("Huấn luyện viên không có sẵn trong khoảng thời gian này");

        session.Status = "Accepted";
        await _context.SaveChangesAsync();

        return new TrainingSessionDto
        {
            SessionId = session.SessionId,
            MemberId = session.MemberId,
            MemberName = session.Member.FullName,
            TrainerId = session.TrainerId,
            TrainerName = session.Trainer.User.FullName ?? session.Trainer.User.UserName ?? "",
            StartTime = session.StartTime,
            EndTime = session.EndTime,
            Status = session.Status,
            Notes = session.Notes,
            CreatedDate = session.CreatedDate
        };
    }

    public async Task<bool> DeleteSessionAsync(int id)
    {
        var session = await _context.TrainingSessions.FindAsync(id);
        if (session == null)
            return false;

        _context.TrainingSessions.Remove(session);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> IsTrainerAvailableAsync(int trainerId, DateTime startTime, DateTime endTime, int? excludeSessionId = null)
    {
        var conflictingSessions = await _context.TrainingSessions
            .Where(ts => ts.TrainerId == trainerId
                && ts.Status != "Cancelled"
                && (excludeSessionId == null || ts.SessionId != excludeSessionId)
                && ((ts.StartTime < endTime && ts.EndTime > startTime)))
            .AnyAsync();

        return !conflictingSessions;
    }
}

