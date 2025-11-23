using GymManagement.Common.DTOs;

namespace GymManagement.BLL.Services;

public interface ITrainingSessionService
{
    Task<IEnumerable<TrainingSessionDto>> GetAllSessionsAsync();
    Task<TrainingSessionDto?> GetSessionByIdAsync(int id);
    Task<IEnumerable<TrainingSessionDto>> GetSessionsByMemberIdAsync(int memberId);
    Task<IEnumerable<TrainingSessionDto>> GetSessionsByTrainerIdAsync(int trainerId);
    Task<IEnumerable<TrainingSessionDto>> GetPendingSessionsByTrainerIdAsync(int trainerId); // Lấy danh sách buổi tập đang chờ cho trainer
    Task<TrainingSessionDto> CreateSessionAsync(CreateTrainingSessionDto dto);
    Task<TrainingSessionDto?> UpdateSessionAsync(int id, UpdateTrainingSessionDto dto);
    Task<TrainingSessionDto?> AcceptSessionAsync(int id); // Trainer chấp nhận session
    Task<bool> DeleteSessionAsync(int id);
    Task<bool> IsTrainerAvailableAsync(int trainerId, DateTime startTime, DateTime endTime, int? excludeSessionId = null);
}

