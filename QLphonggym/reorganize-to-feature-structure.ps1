# Script tổ chức lại cấu trúc folder theo feature/module
# Chạy script này để di chuyển các file vào cấu trúc mới

Write-Host "=== TỔ CHỨC LẠI CẤU TRÚC FOLDER THEO FEATURE ===" -ForegroundColor Cyan
Write-Host ""

$basePath = "QLphonggym"

# Tạo các folder mới theo feature
$featureFolders = @(
    "Controllers/Auth",
    "Controllers/Members",
    "Controllers/Packages",
    "Controllers/Trainers",
    "Controllers/Sessions",
    "Controllers/Attendance",
    "Controllers/Reports",
    "GymManagement.BLL/Services/Auth",
    "GymManagement.BLL/Services/Members",
    "GymManagement.BLL/Services/Packages",
    "GymManagement.BLL/Services/Trainers",
    "GymManagement.BLL/Services/Sessions",
    "GymManagement.BLL/Services/Attendance",
    "GymManagement.BLL/Services/Reports",
    "GymManagement.Common/DTOs/Auth",
    "GymManagement.Common/DTOs/Members",
    "GymManagement.Common/DTOs/Packages",
    "GymManagement.Common/DTOs/Trainers",
    "GymManagement.Common/DTOs/Sessions",
    "GymManagement.Common/DTOs/Attendance",
    "GymManagement.Common/DTOs/Reports"
)

Write-Host "Đang tạo các folder mới..." -ForegroundColor Yellow
foreach ($folder in $featureFolders) {
    $fullPath = Join-Path $basePath $folder
    if (-not (Test-Path $fullPath)) {
        New-Item -ItemType Directory -Path $fullPath -Force | Out-Null
        Write-Host "  ✓ Tạo folder: $folder" -ForegroundColor Green
    }
}

Write-Host ""
Write-Host "Đang di chuyển Controllers..." -ForegroundColor Yellow

# Di chuyển Controllers
$controllerMoves = @{
    "Controllers/AuthController.cs" = "Controllers/Auth/AuthController.cs"
    "Controllers/MembersController.cs" = "Controllers/Members/MembersController.cs"
    "Controllers/MembershipCardsController.cs" = "Controllers/Members/MembershipCardsController.cs"
    "Controllers/PackagesController.cs" = "Controllers/Packages/PackagesController.cs"
    "Controllers/TrainersController.cs" = "Controllers/Trainers/TrainersController.cs"
    "Controllers/TrainingSessionsController.cs" = "Controllers/Sessions/TrainingSessionsController.cs"
    "Controllers/AttendanceController.cs" = "Controllers/Attendance/AttendanceController.cs"
    "Controllers/ReportsController.cs" = "Controllers/Reports/ReportsController.cs"
}

foreach ($move in $controllerMoves.GetEnumerator()) {
    $source = Join-Path $basePath $move.Key
    $dest = Join-Path $basePath $move.Value
    if (Test-Path $source) {
        $destDir = Split-Path $dest -Parent
        if (-not (Test-Path $destDir)) {
            New-Item -ItemType Directory -Path $destDir -Force | Out-Null
        }
        Move-Item -Path $source -Destination $dest -Force
        Write-Host "  ✓ Di chuyển: $($move.Key) -> $($move.Value)" -ForegroundColor Green
    }
}

Write-Host ""
Write-Host "Đang di chuyển Services..." -ForegroundColor Yellow

# Di chuyển Services
$serviceMoves = @{
    "GymManagement.BLL/Services/AuthService.cs" = "GymManagement.BLL/Services/Auth/AuthService.cs"
    "GymManagement.BLL/Services/IAuthService.cs" = "GymManagement.BLL/Services/Auth/IAuthService.cs"
    "GymManagement.BLL/Services/MemberService.cs" = "GymManagement.BLL/Services/Members/MemberService.cs"
    "GymManagement.BLL/Services/IMemberService.cs" = "GymManagement.BLL/Services/Members/IMemberService.cs"
    "GymManagement.BLL/Services/MembershipCardService.cs" = "GymManagement.BLL/Services/Members/MembershipCardService.cs"
    "GymManagement.BLL/Services/IMembershipCardService.cs" = "GymManagement.BLL/Services/Members/IMembershipCardService.cs"
    "GymManagement.BLL/Services/PackageService.cs" = "GymManagement.BLL/Services/Packages/PackageService.cs"
    "GymManagement.BLL/Services/IPackageService.cs" = "GymManagement.BLL/Services/Packages/IPackageService.cs"
    "GymManagement.BLL/Services/TrainingSessionService.cs" = "GymManagement.BLL/Services/Sessions/TrainingSessionService.cs"
    "GymManagement.BLL/Services/ITrainingSessionService.cs" = "GymManagement.BLL/Services/Sessions/ITrainingSessionService.cs"
    "GymManagement.BLL/Services/AttendanceService.cs" = "GymManagement.BLL/Services/Attendance/AttendanceService.cs"
    "GymManagement.BLL/Services/IAttendanceService.cs" = "GymManagement.BLL/Services/Attendance/IAttendanceService.cs"
    "GymManagement.BLL/Services/ReportService.cs" = "GymManagement.BLL/Services/Reports/ReportService.cs"
    "GymManagement.BLL/Services/IReportService.cs" = "GymManagement.BLL/Services/Reports/IReportService.cs"
}

foreach ($move in $serviceMoves.GetEnumerator()) {
    $source = Join-Path $basePath $move.Key
    $dest = Join-Path $basePath $move.Value
    if (Test-Path $source) {
        $destDir = Split-Path $dest -Parent
        if (-not (Test-Path $destDir)) {
            New-Item -ItemType Directory -Path $destDir -Force | Out-Null
        }
        Move-Item -Path $source -Destination $dest -Force
        Write-Host "  ✓ Di chuyển: $($move.Key) -> $($move.Value)" -ForegroundColor Green
    }
}

Write-Host ""
Write-Host "Đang di chuyển DTOs..." -ForegroundColor Yellow

# Di chuyển DTOs
$dtoMoves = @{
    "GymManagement.Common/DTOs/AuthDto.cs" = "GymManagement.Common/DTOs/Auth/AuthDto.cs"
    "GymManagement.Common/DTOs/MemberDto.cs" = "GymManagement.Common/DTOs/Members/MemberDto.cs"
    "GymManagement.Common/DTOs/MembershipCardDto.cs" = "GymManagement.Common/DTOs/Members/MembershipCardDto.cs"
    "GymManagement.Common/DTOs/PackageDto.cs" = "GymManagement.Common/DTOs/Packages/PackageDto.cs"
    "GymManagement.Common/DTOs/TrainingSessionDto.cs" = "GymManagement.Common/DTOs/Sessions/TrainingSessionDto.cs"
    "GymManagement.Common/DTOs/AttendanceDto.cs" = "GymManagement.Common/DTOs/Attendance/AttendanceDto.cs"
    "GymManagement.Common/DTOs/ReportDto.cs" = "GymManagement.Common/DTOs/Reports/ReportDto.cs"
}

foreach ($move in $dtoMoves.GetEnumerator()) {
    $source = Join-Path $basePath $move.Key
    $dest = Join-Path $basePath $move.Value
    if (Test-Path $source) {
        $destDir = Split-Path $dest -Parent
        if (-not (Test-Path $destDir)) {
            New-Item -ItemType Directory -Path $destDir -Force | Out-Null
        }
        Move-Item -Path $source -Destination $dest -Force
        Write-Host "  ✓ Di chuyển: $($move.Key) -> $($move.Value)" -ForegroundColor Green
    }
}

Write-Host ""
Write-Host "=== HOÀN TẤT ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "Lưu ý: Bạn cần cập nhật các namespace và using statements trong các file đã di chuyển!" -ForegroundColor Yellow
Write-Host "Ví dụ: namespace QLphonggym.Controllers.Auth thay vì QLphonggym.Controllers" -ForegroundColor Yellow

