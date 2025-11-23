# Script kiểm tra kết nối SQL Server Database
# Sử dụng: .\TestConnection.ps1

param(
    [string]$ServerName = "KHANH\SQLEXPRESS",
    [string]$DatabaseName = "QLPG"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Kiểm tra kết nối SQL Server Database" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Kiểm tra xem SQL Server có đang chạy không
Write-Host "1. Kiểm tra SQL Server service..." -ForegroundColor Yellow
$sqlService = Get-Service -Name "MSSQL`$$($ServerName.Split('\')[1])" -ErrorAction SilentlyContinue
if ($sqlService) {
    if ($sqlService.Status -eq "Running") {
        Write-Host "   ✓ SQL Server service đang chạy" -ForegroundColor Green
    } else {
        Write-Host "   ✗ SQL Server service không chạy. Status: $($sqlService.Status)" -ForegroundColor Red
        Write-Host "   Hãy khởi động SQL Server service trước." -ForegroundColor Yellow
        exit 1
    }
} else {
    Write-Host "   ⚠ Không tìm thấy SQL Server service. Tiếp tục kiểm tra kết nối..." -ForegroundColor Yellow
}

# Kiểm tra kết nối database
Write-Host ""
Write-Host "2. Kiểm tra kết nối database..." -ForegroundColor Yellow
Write-Host "   Server: $ServerName" -ForegroundColor Gray
Write-Host "   Database: $DatabaseName" -ForegroundColor Gray

$connectionString = "Server=$ServerName;Database=$DatabaseName;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;Connection Timeout=5"

try {
    # Thử kết nối
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    
    Write-Host "   ✓ Kết nối thành công!" -ForegroundColor Green
    
    # Kiểm tra database có tồn tại không
    $query = "SELECT name FROM sys.databases WHERE name = '$DatabaseName'"
    $command = $connection.CreateCommand()
    $command.CommandText = $query
    $result = $command.ExecuteScalar()
    
    if ($result) {
        Write-Host "   ✓ Database '$DatabaseName' tồn tại" -ForegroundColor Green
        
        # Kiểm tra các bảng
        Write-Host ""
        Write-Host "3. Kiểm tra các bảng trong database..." -ForegroundColor Yellow
        $tablesQuery = @"
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME
"@
        $command.CommandText = $tablesQuery
        $reader = $command.ExecuteReader()
        
        $tableCount = 0
        while ($reader.Read()) {
            $tableCount++
            Write-Host "   - $($reader[0])" -ForegroundColor Gray
        }
        $reader.Close()
        
        Write-Host ""
        Write-Host "   ✓ Tìm thấy $tableCount bảng" -ForegroundColor Green
        
        # Kiểm tra users trong AspNetUsers
        Write-Host ""
        Write-Host "4. Kiểm tra users trong hệ thống..." -ForegroundColor Yellow
        $usersQuery = "SELECT COUNT(*) FROM AspNetUsers"
        $command.CommandText = $usersQuery
        $userCount = $command.ExecuteScalar()
        Write-Host "   ✓ Có $userCount user(s) trong hệ thống" -ForegroundColor Green
        
        if ($userCount -gt 0) {
            $usersListQuery = "SELECT UserName, Email FROM AspNetUsers"
            $command.CommandText = $usersListQuery
            $reader = $command.ExecuteReader()
            
            while ($reader.Read()) {
                Write-Host "   - $($reader[0]) ($($reader[1]))" -ForegroundColor Gray
            }
            $reader.Close()
        } else {
            Write-Host "   ⚠ Chưa có user nào. Hãy chạy endpoint /api/auth/seed để tạo users mặc định." -ForegroundColor Yellow
        }
        
    } else {
        Write-Host "   ✗ Database '$DatabaseName' không tồn tại!" -ForegroundColor Red
        Write-Host "   Hãy chạy script Database/Schema.sql để tạo database." -ForegroundColor Yellow
    }
    
    $connection.Close()
    
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "Kết quả: Kết nối thành công!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Cyan
    
} catch {
    Write-Host ""
    Write-Host "   ✗ Lỗi kết nối!" -ForegroundColor Red
    Write-Host "   Chi tiết: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host ""
    Write-Host "Các bước khắc phục:" -ForegroundColor Yellow
    Write-Host "1. Kiểm tra SQL Server có đang chạy không" -ForegroundColor Yellow
    Write-Host "2. Kiểm tra tên server: $ServerName" -ForegroundColor Yellow
    Write-Host "3. Kiểm tra database '$DatabaseName' đã được tạo chưa" -ForegroundColor Yellow
    Write-Host "4. Kiểm tra quyền truy cập (Windows Authentication)" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "Kết quả: Kết nối thất bại!" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Cyan
    exit 1
}

