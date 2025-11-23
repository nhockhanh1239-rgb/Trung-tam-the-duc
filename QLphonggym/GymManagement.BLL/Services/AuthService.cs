using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GymManagement.Common.DTOs;
using GymManagement.DAL;
using GymManagement.DAL.Entities;

namespace GymManagement.BLL.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;
    private readonly GymDbContext _context;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration,
        GymDbContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _context = context;
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByNameAsync(dto.Username);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return null;

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Member";

        var token = GenerateJwtToken(user, role);

        return new AuthResponseDto
        {
            Token = token,
            Username = user.UserName ?? "",
            Email = user.Email ?? "",
            Role = role
        };
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
    {
        var user = new ApplicationUser
        {
            UserName = dto.Username,
            Email = dto.Email,
            FullName = dto.FullName,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return null;

        // Thêm vào role
        var roleExists = await _roleManager.RoleExistsAsync(dto.Role);
        if (!roleExists)
            await _roleManager.CreateAsync(new IdentityRole(dto.Role));

        await _userManager.AddToRoleAsync(user, dto.Role);

        // Nếu role là Trainer, tạo bản ghi Trainer với thông tin đầy đủ
        if (dto.Role == "Trainer")
        {
            var trainer = new Trainer
            {
                UserId = user.Id,
                Specialization = dto.Specialization ?? "Tập luyện tổng hợp",
                Experience = dto.Experience ?? 0,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };
            _context.Trainers.Add(trainer);
            await _context.SaveChangesAsync();
        }

        var token = GenerateJwtToken(user, dto.Role);

        return new AuthResponseDto
        {
            Token = token,
            Username = user.UserName ?? "",
            Email = user.Email ?? "",
            Role = dto.Role
        };
    }

    public async Task SeedDefaultUsersAsync()
    {
        // Tạo các role nếu chúng chưa tồn tại
        var roles = new[] { "Admin", "Trainer", "Member" };
        foreach (var role in roles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
                await _roleManager.CreateAsync(new IdentityRole(role));
        }

        // Tạo người dùng admin mặc định
        var adminEmail = "admin@gym.com";
        var adminUser = await _userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = "admin",
                Email = adminEmail,
                FullName = "Quản trị viên Hệ thống",
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };
            await _userManager.CreateAsync(adminUser, "Admin@123");
            await _userManager.AddToRoleAsync(adminUser, "Admin");
        }

        // Tạo huấn luyện viên mặc định
        var trainerEmail = "trainer@gym.com";
        var trainerUser = await _userManager.FindByEmailAsync(trainerEmail);
        if (trainerUser == null)
        {
            trainerUser = new ApplicationUser
            {
                UserName = "trainer",
                Email = trainerEmail,
                FullName = "Huấn luyện viên",
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };
            await _userManager.CreateAsync(trainerUser, "Trainer@123");
            await _userManager.AddToRoleAsync(trainerUser, "Trainer");

            var trainer = new Trainer
            {
                UserId = trainerUser.Id,
                Specialization = "Tập luyện sức mạnh",
                Experience = 5,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };
            _context.Trainers.Add(trainer);
        }

        // Tạo thành viên mặc định
        var memberEmail = "member@gym.com";
        var memberUser = await _userManager.FindByEmailAsync(memberEmail);
        if (memberUser == null)
        {
            memberUser = new ApplicationUser
            {
                UserName = "member",
                Email = memberEmail,
                FullName = "Thành viên",
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };
            await _userManager.CreateAsync(memberUser, "Member@123");
            await _userManager.AddToRoleAsync(memberUser, "Member");
        }

        await _context.SaveChangesAsync();
    }

    private string GenerateJwtToken(ApplicationUser user, string role)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "YourSecretKeyForJWTTokenGenerationMustBeAtLeast32Characters"));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.UserName ?? ""),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
            new Claim(ClaimTypes.Role, role)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "GymManagement",
            audience: _configuration["Jwt:Audience"] ?? "GymManagement",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

