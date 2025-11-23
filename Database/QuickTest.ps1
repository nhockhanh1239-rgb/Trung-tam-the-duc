# Quick Database Connection Test
$server = "KHANH\SQLEXPRESS"
$database = "QLPG"
$connStr = "Server=$server;Database=$database;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;Connection Timeout=5"

Write-Host "Testing connection to $server\$database..." -ForegroundColor Cyan

try {
    Add-Type -AssemblyName System.Data
    $conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
    $conn.Open()
    Write-Host "SUCCESS: Connected!" -ForegroundColor Green
    
    $cmd = $conn.CreateCommand()
    $cmd.CommandText = "SELECT COUNT(*) FROM AspNetUsers"
    $count = $cmd.ExecuteScalar()
    Write-Host "Users in database: $count" -ForegroundColor Green
    
    $cmd.CommandText = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' ORDER BY TABLE_NAME"
    $reader = $cmd.ExecuteReader()
    Write-Host "`nTables found:" -ForegroundColor Yellow
    while ($reader.Read()) {
        Write-Host "  - $($reader[0])" -ForegroundColor Gray
    }
    $reader.Close()
    
    $conn.Close()
    Write-Host "`nTest completed successfully!" -ForegroundColor Green
} catch {
    Write-Host "ERROR: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

