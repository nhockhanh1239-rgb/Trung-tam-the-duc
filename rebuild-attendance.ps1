# Script để clean và rebuild lại ứng dụng sau khi sửa attendance
Write-Host "=== Dừng tất cả process dotnet đang chạy ===" -ForegroundColor Yellow
Get-Process -Name "dotnet" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2

Write-Host "`n=== Cleaning solution ===" -ForegroundColor Yellow
if (Test-Path "QLphonggym.sln") {
    dotnet clean "QLphonggym.sln" --verbosity quiet
} else {
    dotnet clean "QLphonggym\QLphonggym.csproj" --verbosity quiet
}

Write-Host "`n=== Removing ALL bin and obj folders ===" -ForegroundColor Yellow
Get-ChildItem -Path . -Recurse -Directory -Filter "bin" | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue
Get-ChildItem -Path . -Recurse -Directory -Filter "obj" | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "`n=== Rebuilding solution ===" -ForegroundColor Yellow
if (Test-Path "QLphonggym.sln") {
    dotnet build "QLphonggym.sln" --no-incremental --verbosity minimal
} else {
    dotnet build "QLphonggym\QLphonggym.csproj" --no-incremental --verbosity minimal
}

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n=== Build thành công! ===" -ForegroundColor Green
    Write-Host "Bây giờ hãy restart ứng dụng:" -ForegroundColor Cyan
    Write-Host "  dotnet run --project QLphonggym\QLphonggym.csproj" -ForegroundColor White
} else {
    Write-Host "`n=== Build thất bại! Vui lòng kiểm tra lỗi ở trên ===" -ForegroundColor Red
}
