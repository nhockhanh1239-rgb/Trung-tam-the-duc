using System.Text.Json.Serialization;

namespace GymManagement.Common.DTOs;

public class AttendanceDto
{
    public int AttendanceId { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public int? CardId { get; set; }
    public DateTime CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class CheckInDto
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty; // Số điện thoại (tài khoản đăng nhập)
}

public class CheckOutDto
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty; // Số điện thoại (tài khoản đăng nhập)
}

