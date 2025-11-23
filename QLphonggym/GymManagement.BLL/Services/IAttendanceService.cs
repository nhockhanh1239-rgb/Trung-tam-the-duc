using GymManagement.Common.DTOs;

namespace GymManagement.BLL.Services;

public interface IAttendanceService
{
    Task<AttendanceDto> CheckInAsync(CheckInDto dto);
    Task<AttendanceDto?> CheckOutAsync(CheckOutDto dto);
    Task<IEnumerable<AttendanceDto>> GetAttendanceByMemberIdAsync(int memberId);
    Task<IEnumerable<AttendanceDto>> GetAllAttendanceAsync();
    Task<IEnumerable<AttendanceDto>> GetAttendanceByDateRangeAsync(DateTime startDate, DateTime endDate);
}

