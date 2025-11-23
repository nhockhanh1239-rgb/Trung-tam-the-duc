using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using GymManagement.DAL;
using GymManagement.DAL.Entities;
using GymManagement.BLL.Services;

var builder = WebApplication.CreateBuilder(args);

// Đảm bảo wwwroot được đặt đúng - kiểm tra cả thư mục nguồn và thư mục output
var sourceWwwroot = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
var outputWwwroot = Path.Combine(AppContext.BaseDirectory, "wwwroot");

if (Directory.Exists(outputWwwroot))
{
    builder.Environment.WebRootPath = outputWwwroot;
    Console.WriteLine($"Sử dụng wwwroot từ output: {outputWwwroot}");
}
else if (Directory.Exists(sourceWwwroot))
{
    builder.Environment.WebRootPath = sourceWwwroot;
    Console.WriteLine($"Sử dụng wwwroot từ source: {sourceWwwroot}");
}
else
{
    Console.WriteLine($"CẢNH BÁO: Không tìm thấy thư mục wwwroot ở cả vị trí source và output!");
}

// Xác thực và lấy connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    // Thử các đường dẫn cấu hình thay thế
    connectionString = builder.Configuration["ConnectionStrings:DefaultConnection"];
}

// Ghi log tất cả các nguồn cấu hình để debug
Console.WriteLine("=== Debug Cấu hình ===");
Console.WriteLine($"ConnectionString từ GetConnectionString: {builder.Configuration.GetConnectionString("DefaultConnection") ?? "NULL"}");
Console.WriteLine($"ConnectionString từ truy cập trực tiếp: {builder.Configuration["ConnectionStrings:DefaultConnection"] ?? "NULL"}");

if (string.IsNullOrEmpty(connectionString))
{
    var errorMsg = "ERROR: Connection string 'DefaultConnection' is not configured in appsettings.json";
    Console.WriteLine(errorMsg);
    throw new InvalidOperationException(errorMsg);
}

Console.WriteLine($"Sử dụng connection string: {connectionString.Substring(0, Math.Min(80, connectionString.Length))}...");
Console.WriteLine("==========================");

// Thêm DbContext
builder.Services.AddDbContext<GymDbContext>(options =>
    options.UseSqlServer(connectionString ?? throw new InvalidOperationException("Yêu cầu connection string 'DefaultConnection'")));

// Thêm Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Cài đặt mật khẩu - Cho phép mật khẩu đơn giản cho thành viên
    options.Password.RequireDigit = false; // Không yêu cầu chữ số (để cho phép 123456)
    options.Password.RequireLowercase = false; // Không yêu cầu chữ thường
    options.Password.RequireUppercase = false; // Không yêu cầu chữ hoa
    options.Password.RequireNonAlphanumeric = false; // Không yêu cầu ký tự đặc biệt
    options.Password.RequiredLength = 6; // Độ dài tối thiểu

    // Cài đặt khóa tài khoản
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;

    // Cài đặt người dùng
    options.User.RequireUniqueEmail = false; // Cho phép email trùng hoặc null (vì có thể có nhiều member không có email)
})
.AddEntityFrameworkStores<GymDbContext>()
.AddDefaultTokenProviders();

// Thêm xác thực JWT
var jwtKey = builder.Configuration["Jwt:Key"] ?? "YourSecretKeyForJWTTokenGenerationMustBeAtLeast32CharactersLong";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "GymManagement";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "GymManagement";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero
    };
});

// Thêm các Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IPackageService, PackageService>();
builder.Services.AddScoped<IMembershipCardService, MembershipCardService>();
builder.Services.AddScoped<ITrainingSessionService, TrainingSessionService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IReportService, ReportService>();

// Thêm Controllers với cấu hình JSON
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.WriteIndented = false;
    });

// Thêm CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Cấu hình Swagger/OpenAPI với JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Quản lý Phòng Gym",
        Version = "v1",
        Description = "API Hệ thống Quản lý Phòng Gym với xác thực JWT"
    });

    // Thêm xác thực JWT vào Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Header xác thực JWT sử dụng scheme Bearer. Nhập 'Bearer' [khoảng trắng] và sau đó là token của bạn vào ô nhập văn bản bên dưới.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Log startup
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("=== Ứng dụng đang khởi động ===");

// Tạo người dùng mặc định
try
{
    logger.LogInformation("Đang tạo người dùng mặc định...");
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        var authService = services.GetRequiredService<IAuthService>();
        await authService.SeedDefaultUsersAsync();
        logger.LogInformation("Đã tạo người dùng mặc định thành công");
    }
}
catch (Exception ex)
{
    logger.LogError(ex, "Đã xảy ra lỗi khi tạo người dùng mặc định: {Message}", ex.Message);
    // Không throw - cho phép app tiếp tục chạy
}

// Cấu hình HTTP request pipeline
// Exception handling middleware - phải đặt ĐẦU TIÊN
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // Hiển thị chi tiết exception trong development
}
else
{
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            var exceptionLogger = context.RequestServices.GetRequiredService<ILogger<Program>>();
            var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
            
            if (exception != null)
            {
                exceptionLogger.LogError(exception, "Unhandled exception: {Message}", exception.Message);
            }
            
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";
            
            var response = new { message = exception?.Message ?? "Đã xảy ra lỗi không mong đợi" };
            await context.Response.WriteAsJsonAsync(response);
        });
    });
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Bật static files TRƯỚC các middleware khác
app.UseStaticFiles();

// Bật CORS
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

// Map các API controllers
app.MapControllers();

// Fallback về index.html cho SPA routing - phải đặt cuối cùng
app.MapFallbackToFile("index.html");

logger.LogInformation("=== Ứng dụng đã sẵn sàng ===");
logger.LogInformation("Đang lắng nghe requests...");

try
{
    app.Run();
}
catch (Exception ex)
{
    logger.LogCritical(ex, "Ứng dụng đã crash: {Message}", ex.Message);
    throw;
}
