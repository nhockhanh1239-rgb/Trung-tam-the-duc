using Microsoft.EntityFrameworkCore;
using GymManagement.Common.DTOs;
using GymManagement.DAL;
using GymManagement.DAL.Entities;

namespace GymManagement.BLL.Services;

public class MembershipCardService : IMembershipCardService
{
    private readonly GymDbContext _context;

    public MembershipCardService(GymDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MembershipCardDto>> GetAllCardsAsync()
    {
        var cards = await _context.MembershipCards
            .Include(mc => mc.Member)
            .Include(mc => mc.Package)
            .Select(mc => new MembershipCardDto
            {
                CardId = mc.CardId,
                MemberId = mc.MemberId,
                MemberName = mc.Member.FullName,
                PackageId = mc.PackageId,
                PackageName = mc.Package.Name,
                StartDate = mc.StartDate,
                EndDate = mc.EndDate,
                Status = mc.Status,
                CreatedDate = mc.CreatedDate
            })
            .ToListAsync();

        return cards;
    }

    public async Task<MembershipCardDto?> GetCardByIdAsync(int id)
    {
        var card = await _context.MembershipCards
            .Include(mc => mc.Member)
            .Include(mc => mc.Package)
            .Where(mc => mc.CardId == id)
            .Select(mc => new MembershipCardDto
            {
                CardId = mc.CardId,
                MemberId = mc.MemberId,
                MemberName = mc.Member.FullName,
                PackageId = mc.PackageId,
                PackageName = mc.Package.Name,
                StartDate = mc.StartDate,
                EndDate = mc.EndDate,
                Status = mc.Status,
                CreatedDate = mc.CreatedDate
            })
            .FirstOrDefaultAsync();

        return card;
    }

    public async Task<IEnumerable<MembershipCardDto>> GetCardsByMemberIdAsync(int memberId)
    {
        var cards = await _context.MembershipCards
            .Include(mc => mc.Member)
            .Include(mc => mc.Package)
            .Where(mc => mc.MemberId == memberId)
            .Select(mc => new MembershipCardDto
            {
                CardId = mc.CardId,
                MemberId = mc.MemberId,
                MemberName = mc.Member.FullName,
                PackageId = mc.PackageId,
                PackageName = mc.Package.Name,
                StartDate = mc.StartDate,
                EndDate = mc.EndDate,
                Status = mc.Status,
                CreatedDate = mc.CreatedDate
            })
            .ToListAsync();

        return cards;
    }

    public async Task<MembershipCardDto> CreateCardAsync(CreateMembershipCardDto dto)
    {
        var package = await _context.Packages.FindAsync(dto.PackageId);
        if (package == null)
            throw new ArgumentException("Package not found");

        var member = await _context.Members.FindAsync(dto.MemberId);
        if (member == null)
            throw new ArgumentException("Member not found");

        var endDate = dto.StartDate.AddDays(package.DurationInDays);

        var card = new MembershipCard
        {
            MemberId = dto.MemberId,
            PackageId = dto.PackageId,
            StartDate = dto.StartDate,
            EndDate = endDate,
            Status = "Active",
            CreatedDate = DateTime.UtcNow
        };

        _context.MembershipCards.Add(card);
        await _context.SaveChangesAsync();

        return new MembershipCardDto
        {
            CardId = card.CardId,
            MemberId = card.MemberId,
            MemberName = member.FullName,
            PackageId = card.PackageId,
            PackageName = package.Name,
            StartDate = card.StartDate,
            EndDate = card.EndDate,
            Status = card.Status,
            CreatedDate = card.CreatedDate
        };
    }

    public async Task<MembershipCardDto?> UpdateCardAsync(int id, UpdateMembershipCardDto dto)
    {
        var card = await _context.MembershipCards
            .Include(mc => mc.Member)
            .Include(mc => mc.Package)
            .FirstOrDefaultAsync(mc => mc.CardId == id);

        if (card == null)
            return null;

        if (!string.IsNullOrEmpty(dto.Status))
            card.Status = dto.Status;

        if (dto.EndDate.HasValue)
            card.EndDate = dto.EndDate.Value;

        await _context.SaveChangesAsync();

        return new MembershipCardDto
        {
            CardId = card.CardId,
            MemberId = card.MemberId,
            MemberName = card.Member.FullName,
            PackageId = card.PackageId,
            PackageName = card.Package.Name,
            StartDate = card.StartDate,
            EndDate = card.EndDate,
            Status = card.Status,
            CreatedDate = card.CreatedDate
        };
    }

    public async Task<bool> DeactivateCardAsync(int id)
    {
        var card = await _context.MembershipCards.FindAsync(id);
        if (card == null)
            return false;

        card.Status = "Expired";
        await _context.SaveChangesAsync();

        return true;
    }
}

