-- =============================================
-- Gym Management System - Database Schema
-- SQL Server Database Creation Script
-- =============================================

-- Create Database (optional, uncomment if needed)
-- CREATE DATABASE GymManagement;
-- GO
-- USE GymManagement;
-- GO

-- =============================================
-- 1. Users and Roles (ASP.NET Identity Tables)
-- =============================================

-- Users Table (AspNetUsers)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUsers]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AspNetUsers] (
        [Id] NVARCHAR(450) NOT NULL PRIMARY KEY,
        [UserName] NVARCHAR(256) NULL,
        [NormalizedUserName] NVARCHAR(256) NULL,
        [Email] NVARCHAR(256) NULL,
        [NormalizedEmail] NVARCHAR(256) NULL,
        [EmailConfirmed] BIT NOT NULL DEFAULT 0,
        [PasswordHash] NVARCHAR(MAX) NULL,
        [SecurityStamp] NVARCHAR(MAX) NULL,
        [ConcurrencyStamp] NVARCHAR(MAX) NULL,
        [PhoneNumber] NVARCHAR(MAX) NULL,
        [PhoneNumberConfirmed] BIT NOT NULL DEFAULT 0,
        [TwoFactorEnabled] BIT NOT NULL DEFAULT 0,
        [LockoutEnd] DATETIMEOFFSET NULL,
        [LockoutEnabled] BIT NOT NULL DEFAULT 0,
        [AccessFailedCount] INT NOT NULL DEFAULT 0,
        [FullName] NVARCHAR(255) NULL,
        [DateOfBirth] DATE NULL,
        [Gender] NVARCHAR(10) NULL,
        [Address] NVARCHAR(500) NULL,
        [IsActive] BIT NOT NULL DEFAULT 1,
        [CreatedDate] DATETIME2 NOT NULL DEFAULT GETDATE()
    );
END

-- Roles Table (AspNetRoles)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AspNetRoles]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AspNetRoles] (
        [Id] NVARCHAR(450) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(256) NULL,
        [NormalizedName] NVARCHAR(256) NULL,
        [ConcurrencyStamp] NVARCHAR(MAX) NULL
    );
END

-- User Roles Table (AspNetUserRoles)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUserRoles]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AspNetUserRoles] (
        [UserId] NVARCHAR(450) NOT NULL,
        [RoleId] NVARCHAR(450) NOT NULL,
        PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END

-- User Claims (AspNetUserClaims)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUserClaims]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AspNetUserClaims] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [UserId] NVARCHAR(450) NOT NULL,
        [ClaimType] NVARCHAR(MAX) NULL,
        [ClaimValue] NVARCHAR(MAX) NULL,
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END

-- User Logins (AspNetUserLogins)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUserLogins]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AspNetUserLogins] (
        [LoginProvider] NVARCHAR(450) NOT NULL,
        [ProviderKey] NVARCHAR(450) NOT NULL,
        [ProviderDisplayName] NVARCHAR(MAX) NULL,
        [UserId] NVARCHAR(450) NOT NULL,
        PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END

-- Role Claims (AspNetRoleClaims)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AspNetRoleClaims]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AspNetRoleClaims] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [RoleId] NVARCHAR(450) NOT NULL,
        [ClaimType] NVARCHAR(MAX) NULL,
        [ClaimValue] NVARCHAR(MAX) NULL,
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END

-- User Tokens (AspNetUserTokens)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUserTokens]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AspNetUserTokens] (
        [UserId] NVARCHAR(450) NOT NULL,
        [LoginProvider] NVARCHAR(450) NOT NULL,
        [Name] NVARCHAR(450) NOT NULL,
        [Value] NVARCHAR(MAX) NULL,
        PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END

-- =============================================
-- 2. Members Table
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Members]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Members] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [FullName] NVARCHAR(255) NOT NULL,
        [DateOfBirth] DATE NOT NULL,
        [Gender] NVARCHAR(10) NOT NULL,
        [Phone] NVARCHAR(20) NOT NULL,
        [Email] NVARCHAR(255) NULL,
        [Address] NVARCHAR(500) NULL,
        [CreatedDate] DATETIME2 NOT NULL DEFAULT GETDATE(),
        [IsActive] BIT NOT NULL DEFAULT 1
    );
END

-- Index on Email for faster lookups
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Members_Email' AND object_id = OBJECT_ID(N'[dbo].[Members]'))
BEGIN
    CREATE INDEX [IX_Members_Email] ON [dbo].[Members] ([Email]);
END

-- Index on Phone for faster lookups
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Members_Phone' AND object_id = OBJECT_ID(N'[dbo].[Members]'))
BEGIN
    CREATE INDEX [IX_Members_Phone] ON [dbo].[Members] ([Phone]);
END

-- Index on IsActive
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Members_IsActive' AND object_id = OBJECT_ID(N'[dbo].[Members]'))
BEGIN
    CREATE INDEX [IX_Members_IsActive] ON [dbo].[Members] ([IsActive]);
END

-- =============================================
-- 3. Packages Table
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Packages]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Packages] (
        [PackageId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(255) NOT NULL,
        [Description] NVARCHAR(1000) NULL,
        [DurationInDays] INT NOT NULL,
        [Price] DECIMAL(18,2) NOT NULL,
        [IsActive] BIT NOT NULL DEFAULT 1
    );
END

-- Index on IsActive
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Packages_IsActive' AND object_id = OBJECT_ID(N'[dbo].[Packages]'))
BEGIN
    CREATE INDEX [IX_Packages_IsActive] ON [dbo].[Packages] ([IsActive]);
END

-- =============================================
-- 4. Membership Cards Table
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MembershipCards]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[MembershipCards] (
        [CardId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [MemberId] INT NOT NULL,
        [PackageId] INT NOT NULL,
        [StartDate] DATE NOT NULL,
        [EndDate] DATE NOT NULL,
        [Status] NVARCHAR(20) NOT NULL DEFAULT 'Active', -- Active, Expired, Frozen
        [CreatedDate] DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [FK_MembershipCards_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Members] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_MembershipCards_Packages_PackageId] FOREIGN KEY ([PackageId]) REFERENCES [dbo].[Packages] ([PackageId]) ON DELETE NO ACTION
    );
END

-- Index on MemberId for faster lookups
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_MembershipCards_MemberId' AND object_id = OBJECT_ID(N'[dbo].[MembershipCards]'))
BEGIN
    CREATE INDEX [IX_MembershipCards_MemberId] ON [dbo].[MembershipCards] ([MemberId]);
END

-- Index on Status
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_MembershipCards_Status' AND object_id = OBJECT_ID(N'[dbo].[MembershipCards]'))
BEGIN
    CREATE INDEX [IX_MembershipCards_Status] ON [dbo].[MembershipCards] ([Status]);
END

-- Index on StartDate and EndDate for expiration queries
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_MembershipCards_StartDate_EndDate' AND object_id = OBJECT_ID(N'[dbo].[MembershipCards]'))
BEGIN
    CREATE INDEX [IX_MembershipCards_StartDate_EndDate] ON [dbo].[MembershipCards] ([StartDate], [EndDate]);
END

-- =============================================
-- 5. Trainers Table (links to AspNetUsers)
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Trainers]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Trainers] (
        [TrainerId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [UserId] NVARCHAR(450) NOT NULL,
        [Specialization] NVARCHAR(255) NULL,
        [Experience] INT NULL, -- Years of experience
        [IsActive] BIT NOT NULL DEFAULT 1,
        [CreatedDate] DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [FK_Trainers_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [UQ_Trainers_UserId] UNIQUE ([UserId])
    );
END

-- Index on UserId
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Trainers_UserId' AND object_id = OBJECT_ID(N'[dbo].[Trainers]'))
BEGIN
    CREATE INDEX [IX_Trainers_UserId] ON [dbo].[Trainers] ([UserId]);
END

-- Index on IsActive
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Trainers_IsActive' AND object_id = OBJECT_ID(N'[dbo].[Trainers]'))
BEGIN
    CREATE INDEX [IX_Trainers_IsActive] ON [dbo].[Trainers] ([IsActive]);
END

-- =============================================
-- 6. Training Sessions Table
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TrainingSessions]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[TrainingSessions] (
        [SessionId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [MemberId] INT NOT NULL,
        [TrainerId] INT NOT NULL,
        [StartTime] DATETIME2 NOT NULL,
        [EndTime] DATETIME2 NOT NULL,
        [Status] NVARCHAR(20) NOT NULL DEFAULT 'Booked', -- Booked, Completed, Cancelled
        [Notes] NVARCHAR(1000) NULL,
        [CreatedDate] DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [FK_TrainingSessions_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Members] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_TrainingSessions_Trainers_TrainerId] FOREIGN KEY ([TrainerId]) REFERENCES [dbo].[Trainers] ([TrainerId]) ON DELETE NO ACTION,
        CONSTRAINT [CK_TrainingSessions_EndTime_After_StartTime] CHECK ([EndTime] > [StartTime])
    );
END

-- Index on MemberId
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_TrainingSessions_MemberId' AND object_id = OBJECT_ID(N'[dbo].[TrainingSessions]'))
BEGIN
    CREATE INDEX [IX_TrainingSessions_MemberId] ON [dbo].[TrainingSessions] ([MemberId]);
END

-- Index on TrainerId
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_TrainingSessions_TrainerId' AND object_id = OBJECT_ID(N'[dbo].[TrainingSessions]'))
BEGIN
    CREATE INDEX [IX_TrainingSessions_TrainerId] ON [dbo].[TrainingSessions] ([TrainerId]);
END

-- Index on StartTime and EndTime for schedule conflict checking
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_TrainingSessions_StartTime_EndTime' AND object_id = OBJECT_ID(N'[dbo].[TrainingSessions]'))
BEGIN
    CREATE INDEX [IX_TrainingSessions_StartTime_EndTime] ON [dbo].[TrainingSessions] ([StartTime], [EndTime]);
END

-- Index on Status
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_TrainingSessions_Status' AND object_id = OBJECT_ID(N'[dbo].[TrainingSessions]'))
BEGIN
    CREATE INDEX [IX_TrainingSessions_Status] ON [dbo].[TrainingSessions] ([Status]);
END

-- =============================================
-- 7. Attendance Table
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Attendance]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Attendance] (
        [AttendanceId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [MemberId] INT NOT NULL,
        [CardId] INT NULL,
        [CheckInTime] DATETIME2 NOT NULL,
        [CheckOutTime] DATETIME2 NULL,
        [CreatedDate] DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [FK_Attendance_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Members] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Attendance_MembershipCards_CardId] FOREIGN KEY ([CardId]) REFERENCES [dbo].[MembershipCards] ([CardId]) ON DELETE NO ACTION
    );
END

-- Index on MemberId
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Attendance_MemberId' AND object_id = OBJECT_ID(N'[dbo].[Attendance]'))
BEGIN
    CREATE INDEX [IX_Attendance_MemberId] ON [dbo].[Attendance] ([MemberId]);
END

-- Index on CardId
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Attendance_CardId' AND object_id = OBJECT_ID(N'[dbo].[Attendance]'))
BEGIN
    CREATE INDEX [IX_Attendance_CardId] ON [dbo].[Attendance] ([CardId]);
END

-- Index on CheckInTime for date range queries
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Attendance_CheckInTime' AND object_id = OBJECT_ID(N'[dbo].[Attendance]'))
BEGIN
    CREATE INDEX [IX_Attendance_CheckInTime] ON [dbo].[Attendance] ([CheckInTime]);
END

-- =============================================
-- Seed Initial Data
-- =============================================

-- Seed Roles
IF NOT EXISTS (SELECT * FROM [dbo].[AspNetRoles] WHERE [Name] = 'Admin')
BEGIN
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES (NEWID(), 'Admin', 'ADMIN', NEWID());
END

IF NOT EXISTS (SELECT * FROM [dbo].[AspNetRoles] WHERE [Name] = 'Trainer')
BEGIN
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES (NEWID(), 'Trainer', 'TRAINER', NEWID());
END

IF NOT EXISTS (SELECT * FROM [dbo].[AspNetRoles] WHERE [Name] = 'Member')
BEGIN
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES (NEWID(), 'Member', 'MEMBER', NEWID());
END

GO

