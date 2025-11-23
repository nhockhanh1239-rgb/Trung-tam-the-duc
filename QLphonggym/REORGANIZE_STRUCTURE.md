# Cấu trúc Folder Mới - Tổ chức theo Feature

## Cấu trúc đề xuất:

```
QLphonggym/
├── Controllers/              # API Controllers
│   ├── Auth/
│   │   └── AuthController.cs
│   ├── Members/
│   │   ├── MembersController.cs
│   │   └── MembershipCardsController.cs
│   ├── Packages/
│   │   └── PackagesController.cs
│   ├── Trainers/
│   │   └── TrainersController.cs
│   ├── Sessions/
│   │   └── TrainingSessionsController.cs
│   ├── Attendance/
│   │   └── AttendanceController.cs
│   └── Reports/
│       └── ReportsController.cs
│
├── Services/                 # Business Logic (tách từ BLL)
│   ├── Auth/
│   │   ├── IAuthService.cs
│   │   └── AuthService.cs
│   ├── Members/
│   │   ├── IMemberService.cs
│   │   ├── MemberService.cs
│   │   ├── IMembershipCardService.cs
│   │   └── MembershipCardService.cs
│   ├── Packages/
│   │   ├── IPackageService.cs
│   │   └── PackageService.cs
│   ├── Trainers/
│   │   └── (có thể thêm TrainerService nếu cần)
│   ├── Sessions/
│   │   ├── ITrainingSessionService.cs
│   │   └── TrainingSessionService.cs
│   ├── Attendance/
│   │   ├── IAttendanceService.cs
│   │   └── AttendanceService.cs
│   └── Reports/
│       ├── IReportService.cs
│       └── ReportService.cs
│
├── Models/                  # DTOs và Entities (tách từ Common và DAL)
│   ├── DTOs/
│   │   ├── Auth/
│   │   │   └── AuthDto.cs
│   │   ├── Members/
│   │   │   ├── MemberDto.cs
│   │   │   └── MembershipCardDto.cs
│   │   ├── Packages/
│   │   │   └── PackageDto.cs
│   │   ├── Sessions/
│   │   │   └── TrainingSessionDto.cs
│   │   ├── Attendance/
│   │   │   └── AttendanceDto.cs
│   │   └── Reports/
│   │       └── ReportDto.cs
│   └── Entities/
│       ├── ApplicationUser.cs
│       ├── Member.cs
│       ├── MembershipCard.cs
│       ├── Package.cs
│       ├── Trainer.cs
│       ├── TrainingSession.cs
│       └── Attendance.cs
│
├── Data/                    # Data Access Layer
│   ├── GymDbContext.cs
│   └── Configurations/      # Entity configurations nếu cần
│
└── wwwroot/                # Frontend (giữ nguyên)
    ├── css/
    ├── js/
    └── pages/
```

## Hoặc giữ nguyên cấu trúc hiện tại nhưng tổ chức lại bên trong:

Giữ nguyên các project riêng nhưng tổ chức lại folder bên trong mỗi project.

