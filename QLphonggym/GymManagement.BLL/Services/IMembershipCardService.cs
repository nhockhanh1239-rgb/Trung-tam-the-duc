using GymManagement.Common.DTOs;

namespace GymManagement.BLL.Services;

public interface IMembershipCardService
{
    Task<IEnumerable<MembershipCardDto>> GetAllCardsAsync();
    Task<MembershipCardDto?> GetCardByIdAsync(int id);
    Task<IEnumerable<MembershipCardDto>> GetCardsByMemberIdAsync(int memberId);
    Task<MembershipCardDto> CreateCardAsync(CreateMembershipCardDto dto);
    Task<MembershipCardDto?> UpdateCardAsync(int id, UpdateMembershipCardDto dto);
    Task<bool> DeactivateCardAsync(int id);
}

