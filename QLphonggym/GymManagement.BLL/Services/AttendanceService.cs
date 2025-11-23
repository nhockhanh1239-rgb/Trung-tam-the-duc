using Microsoft.EntityFrameworkCore;
using GymManagement.Common.DTOs;
using GymManagement.DAL;
using GymManagement.DAL.Entities;

namespace GymManagement.BLL.Services;

public class AttendanceService : IAttendanceService
{
    private readonly GymDbContext _context;

    public AttendanceService(GymDbContext context)
    {
        _context = context;
    }

    public async Task<AttendanceDto> CheckInAsync(CheckInDto dto)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(dto.Username))
            throw new ArgumentException("Vui lòng nhập tài khoản (số điện thoại)");

        // Tìm member theo số điện thoại (username)
        var member = await _context.Members
            .Where(m => m.Phone == dto.Username)
            .FirstOrDefaultAsync();

        if (member == null)
            throw new ArgumentException($"Không tìm thấy thành viên với tài khoản: {dto.Username}");

        // Tìm thẻ active của thành viên
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var card = await _context.MembershipCards
            .Include(mc => mc.Member)
            .Where(mc => mc.MemberId == member.Id 
                && mc.Status == "Active"
                && DateOnly.FromDateTime(mc.StartDate) <= today
                && DateOnly.FromDateTime(mc.EndDate) >= today)
            .OrderByDescending(mc => mc.CreatedDate)
            .FirstOrDefaultAsync();

        if (card == null)
            throw new InvalidOperationException("Thành viên không có thẻ thành viên đang hoạt động hoặc thẻ đã hết hạn");

        // Kiểm tra xem thành viên đã có điểm danh mở chưa (đã vào nhưng chưa ra)
        var openAttendance = await _context.Attendances
            .Where(a => a.MemberId == member.Id && a.CheckOutTime == null)
            .OrderByDescending(a => a.CheckInTime)
            .FirstOrDefaultAsync();

        if (openAttendance != null)
            throw new InvalidOperationException("Thành viên đã vào. Vui lòng ra trước.");

        var attendance = new Attendance
        {
            MemberId = member.Id,
            CardId = card.CardId,
            CheckInTime = DateTime.UtcNow,
            CreatedDate = DateTime.UtcNow
        };

        _context.Attendances.Add(attendance);
        await _context.SaveChangesAsync();

        return new AttendanceDto
        {
            AttendanceId = attendance.AttendanceId,
            MemberId = attendance.MemberId,
            MemberName = member.FullName,
            CardId = attendance.CardId,
            CheckInTime = attendance.CheckInTime,
            CheckOutTime = attendance.CheckOutTime,
            CreatedDate = attendance.CreatedDate
        };
    }

    public async Task<AttendanceDto?> CheckOutAsync(CheckOutDto dto)
    {
        // Tìm member theo số điện thoại (username)
        var member = await _context.Members
            .Where(m => m.Phone == dto.Username)
            .FirstOrDefaultAsync();

        if (member == null)
            throw new ArgumentException("Không tìm thấy thành viên với tài khoản này");

        // Tìm điểm danh mở mới nhất cho thành viên này
        var attendance = await _context.Attendances
            .Include(a => a.Member)
            .Where(a => a.MemberId == member.Id && a.CheckOutTime == null)
            .OrderByDescending(a => a.CheckInTime)
            .FirstOrDefaultAsync();

        if (attendance == null)
            return null;

        attendance.CheckOutTime = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return new AttendanceDto
        {
            AttendanceId = attendance.AttendanceId,
            MemberId = attendance.MemberId,
            MemberName = attendance.Member.FullName,
            CardId = attendance.CardId,
            CheckInTime = attendance.CheckInTime,
            CheckOutTime = attendance.CheckOutTime,
            CreatedDate = attendance.CreatedDate
        };
    }

    public async Task<IEnumerable<AttendanceDto>> GetAttendanceByMemberIdAsync(int memberId)
    {
        var attendances = await _context.Attendances
            .Include(a => a.Member)
            .Where(a => a.MemberId == memberId)
            .Select(a => new AttendanceDto
            {
                AttendanceId = a.AttendanceId,
                MemberId = a.MemberId,
                MemberName = a.Member.FullName,
                CardId = a.CardId,
                CheckInTime = a.CheckInTime,
                CheckOutTime = a.CheckOutTime,
                CreatedDate = a.CreatedDate
            })
            .OrderByDescending(a => a.CheckInTime)
            .ToListAsync();

        return attendances;
    }

    public async Task<IEnumerable<AttendanceDto>> GetAllAttendanceAsync()
    {
        var attendances = await _context.Attendances
            .Include(a => a.Member)
            .Select(a => new AttendanceDto
            {
                AttendanceId = a.AttendanceId,
                MemberId = a.MemberId,
                MemberName = a.Member.FullName,
                CardId = a.CardId,
                CheckInTime = a.CheckInTime,
                CheckOutTime = a.CheckOutTime,
                CreatedDate = a.CreatedDate
            })
            .OrderByDescending(a => a.CheckInTime)
            .ToListAsync();

        return attendances;
    }

    public async Task<IEnumerable<AttendanceDto>> GetAttendanceByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var attendances = await _context.Attendances
            .Include(a => a.Member)
            .Where(a => a.CheckInTime >= startDate && a.CheckInTime <= endDate)
            .Select(a => new AttendanceDto
            {
                AttendanceId = a.AttendanceId,
                MemberId = a.MemberId,
                MemberName = a.Member.FullName,
                CardId = a.CardId,
                CheckInTime = a.CheckInTime,
                CheckOutTime = a.CheckOutTime,
                CreatedDate = a.CreatedDate
            })
            .OrderByDescending(a => a.CheckInTime)
            .ToListAsync();

        return attendances;
    }
}

