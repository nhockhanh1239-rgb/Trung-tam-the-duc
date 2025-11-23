# Cấu trúc Folder - Clean Architecture

## Cấu trúc mới (Đề xuất):

```
QLphonggym/
├── src/
│   ├── API/                    # QLphonggym (Web API)
│   │   ├── Controllers/
│   │   ├── Properties/
│   │   ├── wwwroot/
│   │   ├── Program.cs
│   │   └── QLphonggym.csproj
│   │
│   ├── BLL/                    # GymManagement.BLL (Business Logic Layer)
│   │   ├── Services/
│   │   └── GymManagement.BLL.csproj
│   │
│   ├── DAL/                    # GymManagement.DAL (Data Access Layer)
│   │   ├── Entities/
│   │   ├── GymDbContext.cs
│   │   └── GymManagement.DAL.csproj
│   │
│   └── Common/                 # GymManagement.Common (Shared DTOs)
│       ├── DTOs/
│       └── GymManagement.Common.csproj
│
├── Database/                   # SQL Scripts
│   ├── Schema.sql
│   └── ...
│
└── QLphonggym.sln

```

## Lợi ích:
- ✅ Tách biệt rõ ràng các layer
- ✅ Dễ tìm và quản lý code
- ✅ Phù hợp với Clean Architecture
- ✅ Dễ mở rộng và bảo trì

