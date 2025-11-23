# Gym Management System

A full-stack gym management system built with ASP.NET Core 8 Web API and pure HTML/CSS/JavaScript.

## Features

- **Member Management**: Create, update, delete, and manage gym members
- **Service Packages**: Manage gym packages (monthly, yearly, etc.)
- **Membership Cards**: Issue and manage membership cards for members
- **Training Sessions**: Book training sessions with Personal Trainers
- **Attendance Tracking**: Check-in/Check-out system with QR code support
- **Reports**: Revenue reports, active memberships, and expiring memberships alerts
- **Authentication & Authorization**: JWT-based authentication with role-based access (Admin, Trainer, Member)

## Technology Stack

- **Backend**: ASP.NET Core 8 Web API, Entity Framework Core, SQL Server
- **Frontend**: Pure HTML, CSS, JavaScript (no frameworks)
- **Database**: SQL Server
- **Authentication**: JWT Bearer tokens with ASP.NET Core Identity

## Project Structure

```
QLphonggym/
├── QLphonggym/                    # Main API project
│   ├── Controllers/              # API Controllers
│   ├── wwwroot/                  # Frontend static files
│   │   ├── css/                  # Stylesheets
│   │   ├── js/                   # JavaScript files
│   │   └── pages/                # HTML pages
│   ├── GymManagement.Common/     # DTOs and shared models
│   ├── GymManagement.DAL/        # Data Access Layer (Entities, DbContext)
│   └── GymManagement.BLL/        # Business Logic Layer (Services)
└── Database/
    └── Schema.sql                # Database creation script
```

## Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

## Setup Instructions

### 1. Database Setup

1. Open SQL Server Management Studio (SSMS) or use `sqlcmd`
2. Execute the SQL script to create the database:
   ```sql
   -- Run the script: Database/Schema.sql
   ```
   Or use the following command:
   ```bash
   sqlcmd -S (localdb)\mssqllocaldb -i Database/Schema.sql
   ```

3. Update the connection string in `QLphonggym/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GymManagement;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

### 2. Backend Setup

1. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

2. Create database migrations (optional - the app will create the database on first run if it doesn't exist):
   ```bash
   cd QLphonggym
   dotnet ef migrations add InitialCreate --project ../QLphonggym/GymManagement.DAL
   dotnet ef database update
   ```

3. Run the API:
   ```bash
   cd QLphonggym
   dotnet run
   ```

   The API will be available at:
   - HTTPS: `https://localhost:5001` (or similar port shown in console)
   - HTTP: `http://localhost:5000` (or similar port shown in console)

4. Seed default users:
   - Call the endpoint: `POST /api/auth/seed` (available without authentication)
   - This creates default users:
     - **Admin**: username: `admin`, password: `Admin@123`
     - **Trainer**: username: `trainer`, password: `Trainer@123`
     - **Member**: username: `member`, password: `Member@123`

### 3. Frontend Setup

1. Update the API base URL in `QLphonggym/wwwroot/js/apiClient.js`:
   ```javascript
   const API_BASE_URL = 'https://localhost:5001/api'; // Update with your API URL
   ```
   Or use `http://localhost:5000/api` if using HTTP.

2. The frontend is served as static files by the ASP.NET Core application.
   Simply run the API and navigate to the root URL in your browser.

3. Access the application:
   - Open browser: `https://localhost:5001` (or the port shown in console)
   - You'll be redirected to the login page

### 4. Swagger API Documentation

Access Swagger UI at:
- `https://localhost:5001/swagger` (or your API URL + `/swagger`)

## Default Users

After running the seed endpoint (`/api/auth/seed`), you can login with:

| Role | Username | Password |
|------|----------|----------|
| Admin | admin | Admin@123 |
| Trainer | trainer | Trainer@123 |
| Member | member | Member@123 |

## API Endpoints

### Authentication
- `POST /api/auth/login` - Login
- `POST /api/auth/register` - Register new user (Admin only)
- `POST /api/auth/seed` - Seed default users

### Members
- `GET /api/members` - Get all members (Admin, Trainer)
- `GET /api/members/{id}` - Get member by ID (Admin, Trainer)
- `POST /api/members` - Create member (Admin)
- `PUT /api/members/{id}` - Update member (Admin)
- `DELETE /api/members/{id}` - Delete member (Admin)
- `GET /api/members/active` - Get active members (Admin, Trainer)
- `GET /api/members/active-memberships` - Get members with active memberships (Admin, Trainer)

### Packages
- `GET /api/packages` - Get all packages (Public)
- `GET /api/packages/{id}` - Get package by ID (Public)
- `POST /api/packages` - Create package (Admin)
- `PUT /api/packages/{id}` - Update package (Admin)
- `DELETE /api/packages/{id}` - Delete package (Admin)
- `GET /api/packages/active` - Get active packages (Public)

### Membership Cards
- `GET /api/membershipcards` - Get all cards (Admin)
- `GET /api/membershipcards/{id}` - Get card by ID (Admin)
- `GET /api/membershipcards/member/{memberId}` - Get cards by member (Admin, Member)
- `POST /api/membershipcards` - Create card (Admin)
- `PUT /api/membershipcards/{id}` - Update card (Admin)
- `POST /api/membershipcards/{id}/deactivate` - Deactivate card (Admin)

### Training Sessions
- `GET /api/trainingsessions` - Get all sessions (Admin)
- `GET /api/trainingsessions/{id}` - Get session by ID (Admin, Trainer, Member)
- `GET /api/trainingsessions/member/{memberId}` - Get sessions by member (Admin, Trainer, Member)
- `GET /api/trainingsessions/trainer/{trainerId}` - Get sessions by trainer (Admin, Trainer)
- `POST /api/trainingsessions` - Book session (Admin, Member)
- `PUT /api/trainingsessions/{id}` - Update session (Admin, Trainer)
- `DELETE /api/trainingsessions/{id}` - Delete session (Admin, Trainer)

### Attendance
- `POST /api/attendance/checkin` - Check-in with QR code (Admin, Member)
- `POST /api/attendance/checkout` - Check-out (Admin, Member)
- `GET /api/attendance` - Get all attendance (Admin)
- `GET /api/attendance/member/{memberId}` - Get attendance by member (Admin, Member)
- `GET /api/attendance/daterange?startDate=...&endDate=...` - Get attendance by date range (Admin)

### Reports
- `GET /api/reports/active-memberships` - Get members with active memberships (Admin)
- `GET /api/reports/revenue?startDate=...&endDate=...` - Get revenue report (Admin)
- `GET /api/reports/expiring-memberships?days=7` - Get expiring memberships (Admin)

## Roles and Permissions

### Admin
- Full access to all features
- Can manage members, packages, membership cards, training sessions
- Can view all reports
- Can register new users

### Trainer
- Can view members
- Can view and manage their own training sessions
- Can view packages
- Can view attendance

### Member
- Can view own profile and membership cards
- Can view own training sessions
- Can book training sessions
- Can check-in and check-out
- Can view own attendance history

## Development Notes

- The system uses clean architecture with separate layers (API, BLL, DAL, Common)
- All database queries use explicit column selection (no `SELECT *`)
- JWT tokens are stored in localStorage for frontend authentication
- The frontend uses pure JavaScript with no frameworks
- All CSS and JavaScript are in separate files (no inline code)

## Troubleshooting

1. **Database Connection Issues**:
   - Verify SQL Server is running
   - Check connection string in `appsettings.json`
   - Ensure database exists or migrations are applied

2. **API Not Starting**:
   - Check if the port is already in use
   - Verify all NuGet packages are restored
   - Check for compilation errors

3. **Frontend Not Loading**:
   - Verify API is running
   - Check API_BASE_URL in `apiClient.js` matches your API URL
   - Check browser console for CORS errors (CORS is enabled for all origins in development)

4. **Authentication Issues**:
   - Ensure `/api/auth/seed` endpoint was called
   - Check JWT configuration in `appsettings.json`
   - Verify token is being sent in Authorization header

## License

This project is provided as-is for educational/demonstration purposes.

