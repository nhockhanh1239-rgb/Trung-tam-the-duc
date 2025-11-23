using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using GymManagement.Common.DTOs;
using GymManagement.DAL;
using GymManagement.DAL.Entities;

namespace GymManagement.BLL.Services;

public class MemberService : IMemberService
{
    private readonly GymDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<MemberService> _logger;

    public MemberService(
        GymDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ILogger<MemberService> logger)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task<IEnumerable<MemberDto>> GetAllMembersAsync()
    {
        var members = await _context.Members
            .Select(m => new MemberDto
            {
                Id = m.Id,
                FullName = m.FullName,
                DateOfBirth = m.DateOfBirth,
                Gender = m.Gender,
                Phone = m.Phone,
                Email = m.Email,
                Address = m.Address,
                CreatedDate = m.CreatedDate,
                IsActive = m.IsActive
            })
            .ToListAsync();

        return members;
    }

    public async Task<MemberDto?> GetMemberByIdAsync(int id)
    {
        var member = await _context.Members
            .Where(m => m.Id == id)
            .Select(m => new MemberDto
            {
                Id = m.Id,
                FullName = m.FullName,
                DateOfBirth = m.DateOfBirth,
                Gender = m.Gender,
                Phone = m.Phone,
                Email = m.Email,
                Address = m.Address,
                CreatedDate = m.CreatedDate,
                IsActive = m.IsActive
            })
            .FirstOrDefaultAsync();

        return member;
    }

    public async Task<MemberDto> CreateMemberAsync(CreateMemberDto dto)
    {
        // Kiểm tra email trùng lặp (nếu có email)
        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            var existingEmail = await _context.Members
                .AnyAsync(m => m.Email != null && m.Email.ToLower() == dto.Email.ToLower());
            if (existingEmail)
                throw new InvalidOperationException("Email này đã được sử dụng bởi thành viên khác");
        }

        // Kiểm tra số điện thoại trùng lặp
        var existingPhone = await _context.Members
            .AnyAsync(m => m.Phone == dto.Phone);
        if (existingPhone)
            throw new InvalidOperationException("Số điện thoại này đã được sử dụng bởi thành viên khác");

        // Sử dụng số điện thoại làm username
        var username = dto.Phone;
        var defaultPassword = "123456";

        // Kiểm tra username (số điện thoại) đã được sử dụng chưa
        var existingUser = await _userManager.FindByNameAsync(username);
        if (existingUser != null)
            throw new InvalidOperationException("Số điện thoại này đã được sử dụng để tạo tài khoản");

        // Tạo user account với số điện thoại làm username và mật khẩu mặc định
        // Đảm bảo email không null và unique (nếu có email)
        var userEmail = dto.Email;
        if (string.IsNullOrWhiteSpace(userEmail))
        {
            // Nếu không có email, tạo email unique từ số điện thoại
            userEmail = $"{username}@gym.local";
        }
        else
        {
            // Kiểm tra email đã được sử dụng trong AspNetUsers chưa
            var existingUserByEmail = await _userManager.FindByEmailAsync(userEmail);
            if (existingUserByEmail != null)
            {
                // Nếu email đã được dùng, tạo email unique từ số điện thoại
                userEmail = $"{username}@gym.local";
            }
        }

        var user = new ApplicationUser
        {
            UserName = username,
            Email = userEmail,
            FullName = dto.FullName,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        // Tạo user account - UserManager.CreateAsync tự động lưu vào AspNetUsers
        _logger.LogInformation("Đang tạo user account với username: {Username}, email: {Email}", username, userEmail);
        var createUserResult = await _userManager.CreateAsync(user, defaultPassword);
        if (!createUserResult.Succeeded)
        {
            var errors = string.Join(", ", createUserResult.Errors.Select(e => e.Description));
            _logger.LogError("Không thể tạo user account: {Errors}", errors);
            throw new InvalidOperationException($"Không thể tạo tài khoản: {errors}");
        }
        _logger.LogInformation("User account đã được tạo thành công với ID: {UserId}", user.Id);

        // Xác nhận user đã được tạo và lưu vào database
        var createdUser = await _userManager.FindByNameAsync(username);
        if (createdUser == null)
        {
            _logger.LogError("User account không được tìm thấy sau khi tạo: {Username}", username);
            throw new InvalidOperationException("Tài khoản không được tạo thành công");
        }
        _logger.LogInformation("Xác nhận user account đã được lưu vào database: {UserId}", createdUser.Id);

        // Đảm bảo role Member tồn tại
        var roleExists = await _roleManager.RoleExistsAsync("Member");
        if (!roleExists)
        {
            var createRoleResult = await _roleManager.CreateAsync(new IdentityRole("Member"));
            if (!createRoleResult.Succeeded)
                throw new InvalidOperationException("Không thể tạo role Member");
        }

        // Thêm user vào role Member - AddToRoleAsync tự động lưu vào AspNetUserRoles
        _logger.LogInformation("Đang thêm user {UserId} vào role Member", createdUser.Id);
        var addToRoleResult = await _userManager.AddToRoleAsync(createdUser, "Member");
        if (!addToRoleResult.Succeeded)
        {
            var errors = string.Join(", ", addToRoleResult.Errors.Select(e => e.Description));
            _logger.LogError("Không thể thêm role Member: {Errors}", errors);
            throw new InvalidOperationException($"Không thể thêm role Member: {errors}");
        }
        _logger.LogInformation("User đã được thêm vào role Member thành công");

        // Xác nhận user đã được thêm vào role
        var userRoles = await _userManager.GetRolesAsync(createdUser);
        if (!userRoles.Contains("Member"))
        {
            _logger.LogError("Không thể xác nhận role Member đã được gán cho user {UserId}", createdUser.Id);
            throw new InvalidOperationException("Không thể xác nhận role Member đã được gán");
        }
        _logger.LogInformation("Xác nhận user có role: {Roles}", string.Join(", ", userRoles));

        // Tạo member record
        try
        {
            _logger.LogInformation("Đang tạo member record cho: {Phone}", dto.Phone);
            var member = new Member
            {
                FullName = dto.FullName,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Member record đã được lưu vào database: ID={MemberId}, Phone={Phone}", member.Id, member.Phone);

            return new MemberDto
            {
                Id = member.Id,
                FullName = member.FullName,
                DateOfBirth = member.DateOfBirth,
                Gender = member.Gender,
                Phone = member.Phone,
                Email = member.Email,
                Address = member.Address,
                CreatedDate = member.CreatedDate,
                IsActive = member.IsActive
            };
        }
        catch (Exception)
        {
            // Nếu tạo member thất bại, xóa user đã tạo để tránh orphaned user
            try
            {
                await _userManager.DeleteAsync(createdUser);
            }
            catch
            {
                // Ignore nếu không thể xóa user
            }
            throw;
        }
    }

    public async Task<MemberDto?> UpdateMemberAsync(int id, UpdateMemberDto dto)
    {
        var member = await _context.Members.FindAsync(id);
        if (member == null)
            return null;

        // Kiểm tra email trùng lặp (nếu có email và khác với email hiện tại)
        if (!string.IsNullOrWhiteSpace(dto.Email) && member.Email?.ToLower() != dto.Email.ToLower())
        {
            var existingEmail = await _context.Members
                .AnyAsync(m => m.Id != id && m.Email != null && m.Email.ToLower() == dto.Email.ToLower());
            if (existingEmail)
                throw new InvalidOperationException("Email này đã được sử dụng bởi thành viên khác");
        }

        // Lưu số điện thoại cũ để tìm user account
        var oldPhone = member.Phone;
        var phoneChanged = member.Phone != dto.Phone;

        // Kiểm tra số điện thoại trùng lặp (nếu khác với số điện thoại hiện tại)
        if (phoneChanged)
        {
            var existingPhone = await _context.Members
                .AnyAsync(m => m.Id != id && m.Phone == dto.Phone);
            if (existingPhone)
                throw new InvalidOperationException("Số điện thoại này đã được sử dụng bởi thành viên khác");

            // Kiểm tra số điện thoại mới chưa được sử dụng làm username
            var existingUserWithNewPhone = await _userManager.FindByNameAsync(dto.Phone);
            if (existingUserWithNewPhone != null)
                throw new InvalidOperationException("Số điện thoại này đã được sử dụng để tạo tài khoản");
        }

        // Cập nhật thông tin member
        member.FullName = dto.FullName;
        member.DateOfBirth = dto.DateOfBirth;
        member.Gender = dto.Gender;
        member.Phone = dto.Phone;
        member.Email = dto.Email;
        member.Address = dto.Address;
        member.IsActive = dto.IsActive;

        // Nếu số điện thoại thay đổi, cập nhật username của user account
        if (phoneChanged)
        {
            // Tìm user account bằng số điện thoại cũ (username = số điện thoại)
            var user = await _userManager.FindByNameAsync(oldPhone);
            if (user != null)
            {
                // Cập nhật username thành số điện thoại mới
                var setUserNameResult = await _userManager.SetUserNameAsync(user, dto.Phone);
                if (!setUserNameResult.Succeeded)
                {
                    var errors = string.Join(", ", setUserNameResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Không thể cập nhật tên đăng nhập: {errors}");
                }

                // Cập nhật email nếu có thay đổi
                if (dto.Email != null && user.Email != dto.Email)
                {
                    var setEmailResult = await _userManager.SetEmailAsync(user, dto.Email);
                    if (!setEmailResult.Succeeded)
                    {
                        var errors = string.Join(", ", setEmailResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Không thể cập nhật email: {errors}");
                    }
                }

                // Cập nhật FullName nếu có thay đổi
                if (user.FullName != dto.FullName)
                {
                    user.FullName = dto.FullName;
                    await _userManager.UpdateAsync(user);
                }
            }
        }
        else
        {
            // Nếu số điện thoại không đổi nhưng email hoặc FullName thay đổi, cập nhật user account
            var user = await _userManager.FindByNameAsync(member.Phone);
            if (user != null)
            {
                bool userUpdated = false;

                // Cập nhật email nếu có thay đổi
                if (dto.Email != null && user.Email != dto.Email)
                {
                    var setEmailResult = await _userManager.SetEmailAsync(user, dto.Email);
                    if (!setEmailResult.Succeeded)
                    {
                        var errors = string.Join(", ", setEmailResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Không thể cập nhật email: {errors}");
                    }
                    userUpdated = true;
                }

                // Cập nhật FullName nếu có thay đổi
                if (user.FullName != dto.FullName)
                {
                    user.FullName = dto.FullName;
                    userUpdated = true;
                }

                if (userUpdated)
                {
                    await _userManager.UpdateAsync(user);
                }
            }
        }

        await _context.SaveChangesAsync();

        return new MemberDto
        {
            Id = member.Id,
            FullName = member.FullName,
            DateOfBirth = member.DateOfBirth,
            Gender = member.Gender,
            Phone = member.Phone,
            Email = member.Email,
            Address = member.Address,
            CreatedDate = member.CreatedDate,
            IsActive = member.IsActive
        };
    }

    public async Task<bool> DeleteMemberAsync(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member == null)
            return false;

        _context.Members.Remove(member);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<MemberDto>> GetActiveMembersAsync()
    {
        var members = await _context.Members
            .Where(m => m.IsActive)
            .Select(m => new MemberDto
            {
                Id = m.Id,
                FullName = m.FullName,
                DateOfBirth = m.DateOfBirth,
                Gender = m.Gender,
                Phone = m.Phone,
                Email = m.Email,
                Address = m.Address,
                CreatedDate = m.CreatedDate,
                IsActive = m.IsActive
            })
            .ToListAsync();

        return members;
    }

    public async Task<IEnumerable<MemberDto>> GetMembersWithActiveMembershipsAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        
        var memberIds = await _context.MembershipCards
            .Where(mc => mc.Status == "Active" 
                && DateOnly.FromDateTime(mc.StartDate) <= today 
                && DateOnly.FromDateTime(mc.EndDate) >= today)
            .Select(mc => mc.MemberId)
            .Distinct()
            .ToListAsync();

        var members = await _context.Members
            .Where(m => memberIds.Contains(m.Id) && m.IsActive)
            .Select(m => new MemberDto
            {
                Id = m.Id,
                FullName = m.FullName,
                DateOfBirth = m.DateOfBirth,
                Gender = m.Gender,
                Phone = m.Phone,
                Email = m.Email,
                Address = m.Address,
                CreatedDate = m.CreatedDate,
                IsActive = m.IsActive
            })
            .ToListAsync();

        return members;
    }
}

