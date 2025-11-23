# Script tổ chức lại cấu trúc folder theo module
$basePath = "QLphonggym\QLphonggym"

# Tạo các folder cho Controllers
Write-Host "Tạo folder Controllers..."
New-Item -ItemType Directory -Force -Path "$basePath\Controllers\Auth" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\Controllers\Members" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\Controllers\Packages" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\Controllers\Sessions" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\Controllers\Attendance" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\Controllers\Reports" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\Controllers\Trainers" | Out-Null

# Tạo các folder cho Services
Write-Host "Tạo folder Services..."
New-Item -ItemType Directory -Force -Path "$basePath\GymManagement.BLL\Services\Auth" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\GymManagement.BLL\Services\Members" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\GymManagement.BLL\Services\Packages" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\GymManagement.BLL\Services\Sessions" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\GymManagement.BLL\Services\Attendance" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\GymManagement.BLL\Services\Reports" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\GymManagement.BLL\Services\Trainers" | Out-Null

# Tạo các folder cho DTOs
Write-Host "Tạo folder DTOs..."
New-Item -ItemType Directory -Force -Path "$basePath\GymManagement.Common\DTOs\Auth" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\GymManagement.Common\DTOs\Members" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\GymManagement.Common\DTOs\Packages" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\GymManagement.Common\DTOs\Sessions" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\GymManagement.Common\DTOs\Attendance" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\GymManagement.Common\DTOs\Reports" | Out-Null
New-Item -ItemType Directory -Force -Path "$basePath\GymManagement.Common\DTOs\Trainers" | Out-Null

# Di chuyển Controllers
Write-Host "Di chuyển Controllers..."
Move-Item -Path "$basePath\Controllers\AuthController.cs" -Destination "$basePath\Controllers\Auth\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\Controllers\MembersController.cs" -Destination "$basePath\Controllers\Members\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\Controllers\MembershipCardsController.cs" -Destination "$basePath\Controllers\Members\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\Controllers\PackagesController.cs" -Destination "$basePath\Controllers\Packages\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\Controllers\TrainingSessionsController.cs" -Destination "$basePath\Controllers\Sessions\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\Controllers\AttendanceController.cs" -Destination "$basePath\Controllers\Attendance\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\Controllers\ReportsController.cs" -Destination "$basePath\Controllers\Reports\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\Controllers\TrainersController.cs" -Destination "$basePath\Controllers\Trainers\" -Force -ErrorAction SilentlyContinue

# Di chuyển Services
Write-Host "Di chuyển Services..."
Move-Item -Path "$basePath\GymManagement.BLL\Services\AuthService.cs" -Destination "$basePath\GymManagement.BLL\Services\Auth\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.BLL\Services\IAuthService.cs" -Destination "$basePath\GymManagement.BLL\Services\Auth\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.BLL\Services\MemberService.cs" -Destination "$basePath\GymManagement.BLL\Services\Members\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.BLL\Services\IMemberService.cs" -Destination "$basePath\GymManagement.BLL\Services\Members\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.BLL\Services\MembershipCardService.cs" -Destination "$basePath\GymManagement.BLL\Services\Members\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.BLL\Services\IMembershipCardService.cs" -Destination "$basePath\GymManagement.BLL\Services\Members\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.BLL\Services\PackageService.cs" -Destination "$basePath\GymManagement.BLL\Services\Packages\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.BLL\Services\IPackageService.cs" -Destination "$basePath\GymManagement.BLL\Services\Packages\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.BLL\Services\TrainingSessionService.cs" -Destination "$basePath\GymManagement.BLL\Services\Sessions\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.BLL\Services\ITrainingSessionService.cs" -Destination "$basePath\GymManagement.BLL\Services\Sessions\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.BLL\Services\AttendanceService.cs" -Destination "$basePath\GymManagement.BLL\Services\Attendance\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.BLL\Services\IAttendanceService.cs" -Destination "$basePath\GymManagement.BLL\Services\Attendance\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.BLL\Services\ReportService.cs" -Destination "$basePath\GymManagement.BLL\Services\Reports\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.BLL\Services\IReportService.cs" -Destination "$basePath\GymManagement.BLL\Services\Reports\" -Force -ErrorAction SilentlyContinue

# Di chuyển DTOs
Write-Host "Di chuyển DTOs..."
Move-Item -Path "$basePath\GymManagement.Common\DTOs\AuthDto.cs" -Destination "$basePath\GymManagement.Common\DTOs\Auth\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.Common\DTOs\MemberDto.cs" -Destination "$basePath\GymManagement.Common\DTOs\Members\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.Common\DTOs\MembershipCardDto.cs" -Destination "$basePath\GymManagement.Common\DTOs\Members\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.Common\DTOs\PackageDto.cs" -Destination "$basePath\GymManagement.Common\DTOs\Packages\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.Common\DTOs\TrainingSessionDto.cs" -Destination "$basePath\GymManagement.Common\DTOs\Sessions\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.Common\DTOs\AttendanceDto.cs" -Destination "$basePath\GymManagement.Common\DTOs\Attendance\" -Force -ErrorAction SilentlyContinue
Move-Item -Path "$basePath\GymManagement.Common\DTOs\ReportDto.cs" -Destination "$basePath\GymManagement.Common\DTOs\Reports\" -Force -ErrorAction SilentlyContinue

Write-Host "Hoàn tất tổ chức lại cấu trúc folder!"
Write-Host "Lưu ý: Cần cập nhật namespace và using statements trong các file sau khi di chuyển."

