# Script tổ chức lại cấu trúc folder
$rootPath = "C:\Thu hường mai thi\QLphonggym"

Write-Host "=== Bắt đầu tổ chức lại cấu trúc folder ===" -ForegroundColor Green

# Tạo các folder mới
Write-Host "Tạo các folder mới..." -ForegroundColor Yellow
New-Item -ItemType Directory -Path "$rootPath\src\API" -Force | Out-Null
New-Item -ItemType Directory -Path "$rootPath\src\BLL" -Force | Out-Null
New-Item -ItemType Directory -Path "$rootPath\src\DAL" -Force | Out-Null
New-Item -ItemType Directory -Path "$rootPath\src\Common" -Force | Out-Null

# Di chuyển API project
Write-Host "Di chuyển API project..." -ForegroundColor Yellow
$apiSource = "$rootPath\QLphonggym"
$apiDest = "$rootPath\src\API"

if (Test-Path $apiSource) {
    Get-ChildItem -Path $apiSource -Exclude "bin","obj","GymManagement.*","*.user" | ForEach-Object {
        Copy-Item -Path $_.FullName -Destination $apiDest -Recurse -Force
    }
    Write-Host "✓ Đã di chuyển API files" -ForegroundColor Green
}

# Di chuyển BLL
Write-Host "Di chuyển BLL..." -ForegroundColor Yellow
$bllSource = "$rootPath\QLphonggym\GymManagement.BLL"
$bllDest = "$rootPath\src\BLL"

if (Test-Path $bllSource) {
    Get-ChildItem -Path $bllSource -Exclude "bin","obj","*.user" | ForEach-Object {
        Copy-Item -Path $_.FullName -Destination $bllDest -Recurse -Force
    }
    Write-Host "✓ Đã di chuyển BLL files" -ForegroundColor Green
}

# Di chuyển DAL
Write-Host "Di chuyển DAL..." -ForegroundColor Yellow
$dalSource = "$rootPath\QLphonggym\GymManagement.DAL"
$dalDest = "$rootPath\src\DAL"

if (Test-Path $dalSource) {
    Get-ChildItem -Path $dalSource -Exclude "bin","obj","*.user" | ForEach-Object {
        Copy-Item -Path $_.FullName -Destination $dalDest -Recurse -Force
    }
    Write-Host "✓ Đã di chuyển DAL files" -ForegroundColor Green
}

# Di chuyển Common
Write-Host "Di chuyển Common..." -ForegroundColor Yellow
$commonSource = "$rootPath\QLphonggym\GymManagement.Common"
$commonDest = "$rootPath\src\Common"

if (Test-Path $commonSource) {
    Get-ChildItem -Path $commonSource -Exclude "bin","obj","*.user" | ForEach-Object {
        Copy-Item -Path $_.FullName -Destination $commonDest -Recurse -Force
    }
    Write-Host "✓ Đã di chuyển Common files" -ForegroundColor Green
}

Write-Host "`n=== Hoàn tất! ===" -ForegroundColor Green
Write-Host "Vui lòng kiểm tra và cập nhật các file .csproj và .sln" -ForegroundColor Yellow

