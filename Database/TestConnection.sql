-- Script SQL để kiểm tra kết nối và thông tin database
-- Sử dụng: Chạy script này trong SQL Server Management Studio

USE QLPG;
GO

PRINT '========================================';
PRINT 'Kiểm tra kết nối và thông tin database';
PRINT '========================================';
PRINT '';

-- 1. Kiểm tra database hiện tại
PRINT '1. Database hiện tại:';
SELECT DB_NAME() AS CurrentDatabase;
PRINT '';

-- 2. Liệt kê tất cả các bảng
PRINT '2. Danh sách các bảng trong database:';
SELECT 
    TABLE_SCHEMA,
    TABLE_NAME,
    (SELECT COUNT(*) 
     FROM INFORMATION_SCHEMA.COLUMNS 
     WHERE TABLE_NAME = t.TABLE_NAME 
     AND TABLE_SCHEMA = t.TABLE_SCHEMA) AS ColumnCount
FROM INFORMATION_SCHEMA.TABLES t
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_SCHEMA, TABLE_NAME;
PRINT '';

-- 3. Kiểm tra số lượng users
PRINT '3. Số lượng users trong hệ thống:';
SELECT COUNT(*) AS UserCount FROM AspNetUsers;
PRINT '';

-- 4. Liệt kê tất cả users
PRINT '4. Danh sách users:';
SELECT 
    UserName,
    Email,
    FullName,
    IsActive,
    CreatedDate
FROM AspNetUsers
ORDER BY CreatedDate;
PRINT '';

-- 5. Kiểm tra roles
PRINT '5. Danh sách roles:';
SELECT 
    r.Name AS RoleName,
    COUNT(ur.UserId) AS UserCount
FROM AspNetRoles r
LEFT JOIN AspNetUserRoles ur ON r.Id = ur.RoleId
GROUP BY r.Name
ORDER BY r.Name;
PRINT '';

-- 6. Kiểm tra user-role assignments
PRINT '6. Phân quyền users:';
SELECT 
    u.UserName,
    u.Email,
    r.Name AS RoleName
FROM AspNetUsers u
INNER JOIN AspNetUserRoles ur ON u.Id = ur.UserId
INNER JOIN AspNetRoles r ON ur.RoleId = r.Id
ORDER BY u.UserName, r.Name;
PRINT '';

-- 7. Kiểm tra các bảng dữ liệu chính
PRINT '7. Số lượng bản ghi trong các bảng chính:';
SELECT 'Members' AS TableName, COUNT(*) AS RecordCount FROM Members
UNION ALL
SELECT 'Packages', COUNT(*) FROM Packages
UNION ALL
SELECT 'MembershipCards', COUNT(*) FROM MembershipCards
UNION ALL
SELECT 'Trainers', COUNT(*) FROM Trainers
UNION ALL
SELECT 'TrainingSessions', COUNT(*) FROM TrainingSessions
UNION ALL
SELECT 'Attendance', COUNT(*) FROM Attendance;
PRINT '';

PRINT '========================================';
PRINT 'Hoàn thành kiểm tra!';
PRINT '========================================';

