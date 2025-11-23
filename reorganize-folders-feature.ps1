# Script tái cấu trúc folder theo feature
$basePath = "QLphonggym"

# 1. Tạo folder cho Controllers
Write-Host "Creating controller folders..."
$controllerFolders = @("Auth", "Members", "Packages", "Trainers", "Sessions", "Attendance", "Reports")
foreach ($folder in $controllerFolders) {
    $path = Join-Path $basePath "Controllers\$folder"
    if (-not (Test-Path $path)) {
        New-Item -ItemType Directory -Path $path -Force | Out-Null
    }
}

# 2. Di chuyển Controllers
Write-Host "Moving controllers..."
$controllers = @{
    "AuthController.cs" = "Auth"
    "MembersController.cs" = "Members"
    "MembershipCardsController.cs" = "Members"
    "PackagesController.cs" = "Packages"
    "TrainersController.cs" = "Trainers"
    "TrainingSessionsController.cs" = "Sessions"
    "AttendanceController.cs" = "Attendance"
    "ReportsController.cs" = "Reports"
}

foreach ($file in $controllers.Keys) {
    $source = Join-Path $basePath "Controllers\$file"
    $dest = Join-Path $basePath "Controllers\$($controllers[$file])\$file"
    if (Test-Path $source) {
        Move-Item -Path $source -Destination $dest -Force
        Write-Host "  Moved $file to $($controllers[$file])"
    }
}

# 3. Tạo folder cho Services
Write-Host "Creating service folders..."
$serviceFolders = @("Auth", "Members", "Packages", "Trainers", "Sessions", "Attendance", "Reports")
foreach ($folder in $serviceFolders) {
    $path = Join-Path $basePath "GymManagement.BLL\Services\$folder"
    if (-not (Test-Path $path)) {
        New-Item -ItemType Directory -Path $path -Force | Out-Null
    }
}

# 4. Di chuyển Services
Write-Host "Moving services..."
$services = @{
    "AuthService.cs" = "Auth"
    "IAuthService.cs" = "Auth"
    "MemberService.cs" = "Members"
    "IMemberService.cs" = "Members"
    "MembershipCardService.cs" = "Members"
    "IMembershipCardService.cs" = "Members"
    "PackageService.cs" = "Packages"
    "IPackageService.cs" = "Packages"
    "TrainingSessionService.cs" = "Sessions"
    "ITrainingSessionService.cs" = "Sessions"
    "AttendanceService.cs" = "Attendance"
    "IAttendanceService.cs" = "Attendance"
    "ReportService.cs" = "Reports"
    "IReportService.cs" = "Reports"
}

foreach ($file in $services.Keys) {
    $source = Join-Path $basePath "GymManagement.BLL\Services\$file"
    $dest = Join-Path $basePath "GymManagement.BLL\Services\$($services[$file])\$file"
    if (Test-Path $source) {
        Move-Item -Path $source -Destination $dest -Force
        Write-Host "  Moved $file to $($services[$file])"
    }
}

# 5. Tạo folder cho DTOs
Write-Host "Creating DTO folders..."
$dtoFolders = @("Auth", "Members", "Packages", "Trainers", "Sessions", "Attendance", "Reports")
foreach ($folder in $dtoFolders) {
    $path = Join-Path $basePath "GymManagement.Common\DTOs\$folder"
    if (-not (Test-Path $path)) {
        New-Item -ItemType Directory -Path $path -Force | Out-Null
    }
}

# 6. Di chuyển DTOs
Write-Host "Moving DTOs..."
$dtos = @{
    "AuthDto.cs" = "Auth"
    "MemberDto.cs" = "Members"
    "MembershipCardDto.cs" = "Members"
    "PackageDto.cs" = "Packages"
    "TrainingSessionDto.cs" = "Sessions"
    "AttendanceDto.cs" = "Attendance"
    "ReportDto.cs" = "Reports"
}

foreach ($file in $dtos.Keys) {
    $source = Join-Path $basePath "GymManagement.Common\DTOs\$file"
    $dest = Join-Path $basePath "GymManagement.Common\DTOs\$($dtos[$file])\$file"
    if (Test-Path $source) {
        Move-Item -Path $source -Destination $dest -Force
        Write-Host "  Moved $file to $($dtos[$file])"
    }
}

# 7. Tạo folder cho Entities
Write-Host "Creating entity folders..."
$entityFolders = @("Auth", "Members", "Packages", "Trainers", "Sessions", "Attendance")
foreach ($folder in $entityFolders) {
    $path = Join-Path $basePath "GymManagement.DAL\Entities\$folder"
    if (-not (Test-Path $path)) {
        New-Item -ItemType Directory -Path $path -Force | Out-Null
    }
}

# 8. Di chuyển Entities
Write-Host "Moving entities..."
$entities = @{
    "ApplicationUser.cs" = "Auth"
    "Member.cs" = "Members"
    "MembershipCard.cs" = "Members"
    "Package.cs" = "Packages"
    "Trainer.cs" = "Trainers"
    "TrainingSession.cs" = "Sessions"
    "Attendance.cs" = "Attendance"
}

foreach ($file in $entities.Keys) {
    $source = Join-Path $basePath "GymManagement.DAL\Entities\$file"
    $dest = Join-Path $basePath "GymManagement.DAL\Entities\$($entities[$file])\$file"
    if (Test-Path $source) {
        Move-Item -Path $source -Destination $dest -Force
        Write-Host "  Moved $file to $($entities[$file])"
    }
}

Write-Host "`nReorganization complete!"

