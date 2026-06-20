-- ============================================================
--   Najah Library — قاعدة البيانات الكاملة
--   إنشاء: 2026-06-15
--   الإصدار: ASP.NET Core 9 + EF Core 9
-- ============================================================

-- 1. إنشاء قاعدة البيانات إن لم تكن موجودة
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'NajahLibraryDb')
BEGIN
    CREATE DATABASE [NajahLibraryDb]
        COLLATE Arabic_CI_AS;
    PRINT 'تم إنشاء قاعدة البيانات NajahLibraryDb بنجاح ✓';
END
ELSE
BEGIN
    PRINT 'قاعدة البيانات NajahLibraryDb موجودة مسبقاً ✓';
END
GO

USE [NajahLibraryDb];
GO

-- ============================================================
--   الجداول والفهارس (EF Core Idempotent Migration)
-- ============================================================

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [ArticleCategories] (
        [Id] int NOT NULL IDENTITY,
        [NameAr] nvarchar(max) NOT NULL,
        [NameFr] nvarchar(max) NOT NULL,
        [Slug] nvarchar(max) NOT NULL,
        [ColorHex] nvarchar(max) NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_ArticleCategories] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [AuditLogs] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(max) NULL,
        [Action] nvarchar(200) NOT NULL,
        [EntityType] nvarchar(100) NOT NULL,
        [EntityId] nvarchar(max) NULL,
        [OldValues] nvarchar(max) NULL,
        [NewValues] nvarchar(max) NULL,
        [IpAddress] nvarchar(50) NULL,
        [UserAgent] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [Roles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [ServiceCategories] (
        [Id] int NOT NULL IDENTITY,
        [NameAr] nvarchar(200) NOT NULL,
        [NameFr] nvarchar(200) NOT NULL,
        [DescriptionAr] nvarchar(max) NULL,
        [DescriptionFr] nvarchar(max) NULL,
        [IconClass] nvarchar(100) NULL,
        [ColorHex] nvarchar(20) NULL,
        [ImageUrl] nvarchar(500) NULL,
        [SortOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_ServiceCategories] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [Users] (
        [Id] nvarchar(450) NOT NULL,
        [FirstName] nvarchar(max) NOT NULL,
        [LastName] nvarchar(max) NOT NULL,
        [CIN] nvarchar(max) NULL,
        [Phone2] nvarchar(max) NULL,
        [Address] nvarchar(max) NULL,
        [City] nvarchar(max) NULL,
        [AvatarUrl] nvarchar(max) NULL,
        [PreferredLanguage] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [LastLoginAt] datetime2 NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [RoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_RoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleClaims_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [Services] (
        [Id] int NOT NULL IDENTITY,
        [CategoryId] int NOT NULL,
        [NameAr] nvarchar(300) NOT NULL,
        [NameFr] nvarchar(300) NOT NULL,
        [DescriptionAr] nvarchar(max) NULL,
        [DescriptionFr] nvarchar(max) NULL,
        [RequiredDocumentsAr] nvarchar(max) NULL,
        [RequiredDocumentsFr] nvarchar(max) NULL,
        [Price] decimal(10,2) NOT NULL,
        [DiscountedPrice] decimal(10,2) NULL,
        [EstimatedDays] int NOT NULL,
        [IconClass] nvarchar(max) NULL,
        [ImageUrl] nvarchar(max) NULL,
        [IsActive] bit NOT NULL,
        [IsFeatured] bit NOT NULL,
        [AllowOnlineRequest] bit NOT NULL,
        [AllowAppointment] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [TotalRequests] int NOT NULL,
        [AverageRating] float NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Services] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Services_ServiceCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [ServiceCategories] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [Articles] (
        [Id] int NOT NULL IDENTITY,
        [CategoryId] int NULL,
        [TitleAr] nvarchar(500) NOT NULL,
        [TitleFr] nvarchar(500) NOT NULL,
        [Slug] nvarchar(500) NOT NULL,
        [SummaryAr] nvarchar(max) NULL,
        [SummaryFr] nvarchar(max) NULL,
        [ContentAr] nvarchar(max) NOT NULL,
        [ContentFr] nvarchar(max) NOT NULL,
        [ImageUrl] nvarchar(max) NULL,
        [AuthorId] nvarchar(450) NULL,
        [IsPublished] bit NOT NULL,
        [IsFeatured] bit NOT NULL,
        [ViewsCount] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [PublishedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Articles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Articles_ArticleCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [ArticleCategories] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_Articles_Users_AuthorId] FOREIGN KEY ([AuthorId]) REFERENCES [Users] ([Id]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [Clients] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Profession] nvarchar(max) NULL,
        [Notes] nvarchar(max) NULL,
        [TotalRequests] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Clients] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Clients_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [Employees] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Position] nvarchar(150) NOT NULL,
        [Department] nvarchar(max) NULL,
        [IsAvailable] bit NOT NULL,
        [HiredAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Employees] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Employees_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [Notifications] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [TitleAr] nvarchar(300) NOT NULL,
        [TitleFr] nvarchar(300) NOT NULL,
        [MessageAr] nvarchar(2000) NOT NULL,
        [MessageFr] nvarchar(2000) NOT NULL,
        [Type] int NOT NULL,
        [Channel] int NOT NULL,
        [IsRead] bit NOT NULL,
        [ActionUrl] nvarchar(max) NULL,
        [RelatedEntityId] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [ReadAt] datetime2 NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [UserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_UserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserClaims_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [UserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_UserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_UserLogins_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [UserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [UserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_UserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_UserTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [Appointments] (
        [Id] int NOT NULL IDENTITY,
        [ClientId] int NOT NULL,
        [ServiceId] int NOT NULL,
        [EmployeeId] int NULL,
        [AppointmentDate] datetime2 NOT NULL,
        [AppointmentTime] time NOT NULL,
        [DurationMinutes] int NOT NULL,
        [Status] int NOT NULL,
        [ClientNotes] nvarchar(max) NULL,
        [AdminNotes] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [ConfirmedAt] datetime2 NULL,
        CONSTRAINT [PK_Appointments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Appointments_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Appointments_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Employees] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_Appointments_Services_ServiceId] FOREIGN KEY ([ServiceId]) REFERENCES [Services] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [ServiceRequests] (
        [Id] int NOT NULL IDENTITY,
        [TrackingNumber] nvarchar(20) NOT NULL,
        [ServiceId] int NOT NULL,
        [ClientId] int NOT NULL,
        [AssignedEmployeeId] int NULL,
        [Status] int NOT NULL,
        [ClientNotes] nvarchar(max) NULL,
        [AdminNotes] nvarchar(max) NULL,
        [RejectionReason] nvarchar(max) NULL,
        [ServicePrice] decimal(10,2) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CompletedAt] datetime2 NULL,
        [EstimatedCompletionAt] datetime2 NULL,
        CONSTRAINT [PK_ServiceRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ServiceRequests_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ServiceRequests_Employees_AssignedEmployeeId] FOREIGN KEY ([AssignedEmployeeId]) REFERENCES [Employees] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_ServiceRequests_Services_ServiceId] FOREIGN KEY ([ServiceId]) REFERENCES [Services] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [Payments] (
        [Id] int NOT NULL IDENTITY,
        [RequestId] int NOT NULL,
        [Amount] decimal(10,2) NOT NULL,
        [PaidAmount] decimal(10,2) NULL,
        [Method] int NOT NULL,
        [Status] int NOT NULL,
        [TransactionReference] nvarchar(200) NULL,
        [ReceiptImageUrl] nvarchar(max) NULL,
        [Notes] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [PaidAt] datetime2 NULL,
        CONSTRAINT [PK_Payments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Payments_ServiceRequests_RequestId] FOREIGN KEY ([RequestId]) REFERENCES [ServiceRequests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [RequestStatusHistories] (
        [Id] int NOT NULL IDENTITY,
        [RequestId] int NOT NULL,
        [Status] int NOT NULL,
        [Note] nvarchar(max) NULL,
        [ChangedByUserId] nvarchar(max) NOT NULL,
        [ChangedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_RequestStatusHistories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RequestStatusHistories_ServiceRequests_RequestId] FOREIGN KEY ([RequestId]) REFERENCES [ServiceRequests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [Reviews] (
        [Id] int NOT NULL IDENTITY,
        [ServiceId] int NOT NULL,
        [ClientId] int NOT NULL,
        [RequestId] int NULL,
        [Rating] int NOT NULL,
        [Comment] nvarchar(2000) NULL,
        [IsPublished] bit NOT NULL,
        [IsVerified] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Reviews] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Reviews_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Reviews_ServiceRequests_RequestId] FOREIGN KEY ([RequestId]) REFERENCES [ServiceRequests] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_Reviews_Services_ServiceId] FOREIGN KEY ([ServiceId]) REFERENCES [Services] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE TABLE [ServiceRequestFiles] (
        [Id] int NOT NULL IDENTITY,
        [RequestId] int NOT NULL,
        [FileName] nvarchar(max) NOT NULL,
        [OriginalFileName] nvarchar(max) NOT NULL,
        [FilePath] nvarchar(max) NOT NULL,
        [ContentType] nvarchar(max) NOT NULL,
        [FileSizeBytes] bigint NOT NULL,
        [Description] nvarchar(max) NULL,
        [IsClientUpload] bit NOT NULL,
        [UploadedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_ServiceRequestFiles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ServiceRequestFiles_ServiceRequests_RequestId] FOREIGN KEY ([RequestId]) REFERENCES [ServiceRequests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_Appointments_ClientId] ON [Appointments] ([ClientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_Appointments_EmployeeId] ON [Appointments] ([EmployeeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_Appointments_ServiceId] ON [Appointments] ([ServiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_Articles_AuthorId] ON [Articles] ([AuthorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_Articles_CategoryId] ON [Articles] ([CategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Articles_Slug] ON [Articles] ([Slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Clients_UserId] ON [Clients] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Employees_UserId] ON [Employees] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_Notifications_UserId] ON [Notifications] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Payments_RequestId] ON [Payments] ([RequestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_RequestStatusHistories_RequestId] ON [RequestStatusHistories] ([RequestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_Reviews_ClientId] ON [Reviews] ([ClientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Reviews_RequestId] ON [Reviews] ([RequestId]) WHERE [RequestId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_Reviews_ServiceId] ON [Reviews] ([ServiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_RoleClaims_RoleId] ON [RoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [Roles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_ServiceRequestFiles_RequestId] ON [ServiceRequestFiles] ([RequestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_ServiceRequests_AssignedEmployeeId] ON [ServiceRequests] ([AssignedEmployeeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_ServiceRequests_ClientId] ON [ServiceRequests] ([ClientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_ServiceRequests_ServiceId] ON [ServiceRequests] ([ServiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ServiceRequests_TrackingNumber] ON [ServiceRequests] ([TrackingNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_Services_CategoryId] ON [Services] ([CategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_UserClaims_UserId] ON [UserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_UserLogins_UserId] ON [UserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [Users] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [Users] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614222856_InitialSmartAdmin'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260614222856_InitialSmartAdmin', N'9.0.0');
END;

COMMIT;
GO

-- ============================================================
--   Migration 2: AddShopProducts (2026-06-15)
--   جداول المنتجات والمكتبة
-- ============================================================

BEGIN TRANSACTION;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260615141923_AddShopProducts'
)
BEGIN
    CREATE TABLE [ProductCategories] (
        [Id]        int            NOT NULL IDENTITY,
        [NameAr]    nvarchar(150)  NOT NULL,
        [NameFr]    nvarchar(150)  NOT NULL,
        [IconClass] nvarchar(100)  NULL,
        [ColorHex]  nvarchar(20)   NULL,
        [ImageUrl]  nvarchar(500)  NULL,
        [IsActive]  bit            NOT NULL,
        [SortOrder] int            NOT NULL,
        CONSTRAINT [PK_ProductCategories] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260615141923_AddShopProducts'
)
BEGIN
    CREATE TABLE [Products] (
        [Id]              int            NOT NULL IDENTITY,
        [CategoryId]      int            NOT NULL,
        [NameAr]          nvarchar(300)  NOT NULL,
        [NameFr]          nvarchar(300)  NOT NULL,
        [DescriptionAr]   nvarchar(max)  NULL,
        [DescriptionFr]   nvarchar(max)  NULL,
        [Price]           decimal(10,2)  NOT NULL,
        [DiscountedPrice] decimal(10,2)  NULL,
        [StockQuantity]   int            NOT NULL,
        [ImageUrl]        nvarchar(600)  NULL,
        [Brand]           nvarchar(100)  NULL,
        [IsActive]        bit            NOT NULL,
        [IsFeatured]      bit            NOT NULL,
        [SortOrder]       int            NOT NULL,
        [TotalSales]      int            NOT NULL,
        [AverageRating]   float          NOT NULL,
        [CreatedAt]       datetime2      NOT NULL,
        CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Products_ProductCategories_CategoryId]
            FOREIGN KEY ([CategoryId]) REFERENCES [ProductCategories] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260615141923_AddShopProducts'
)
BEGIN
    CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260615141923_AddShopProducts'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260615141923_AddShopProducts', N'9.0.0');
END;

COMMIT;
GO

-- ============================================================
--   SECTION 3: SEED DATA — البيانات الأولية
-- ============================================================
--  الترتيب مهم: Roles ← ServiceCategories ← Services
--               ← ArticleCategories ← Articles
--               ← ProductCategories ← Products
--
--  ملاحظة: المستخدمون (Users, Clients, Employees) والطلبات
--  يُنشأون تلقائياً عبر DataSeeder عند أول تشغيل للتطبيق.
-- ============================================================

-- ─── 1. الأدوار (Roles) ────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [NormalizedName] = N'ADMIN')
BEGIN
    INSERT INTO [Roles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp]) VALUES
    (N'00000000-0000-0000-0000-000000000001', N'Admin',    N'ADMIN',    NEWID()),
    (N'00000000-0000-0000-0000-000000000002', N'Employee', N'EMPLOYEE', NEWID()),
    (N'00000000-0000-0000-0000-000000000003', N'Client',   N'CLIENT',   NEWID());
END;
GO

-- ─── 2. فئات الخدمات (ServiceCategories) ──────────────────
IF NOT EXISTS (SELECT 1 FROM [ServiceCategories])
BEGIN
    INSERT INTO [ServiceCategories]
        ([NameAr], [NameFr], [IconClass], [ColorHex], [ImageUrl], [SortOrder], [IsActive], [CreatedAt])
    VALUES
    (N'التسجيل والدراسة',  N'Inscription et Formation',  N'fas fa-graduation-cap', N'#C41E3A', NULL, 1, 1, GETUTCDATE()),
    (N'خدمات التشغيل',     N'Services d''Emploi',        N'fas fa-briefcase',      N'#006233', NULL, 2, 1, GETUTCDATE()),
    (N'الوثائق الإدارية',  N'Documents Administratifs',  N'fas fa-file-alt',       N'#C41E3A', NULL, 3, 1, GETUTCDATE()),
    (N'خدمات السيارات',    N'Services Automobile',       N'fas fa-car',            N'#006233', NULL, 4, 1, GETUTCDATE()),
    (N'خدمات الشركات',     N'Services Entreprise',       N'fas fa-building',       N'#C41E3A', NULL, 5, 1, GETUTCDATE()),
    (N'الخدمات الرقمية',   N'Services Numériques',       N'fas fa-laptop-code',    N'#006233', NULL, 6, 1, GETUTCDATE()),
    (N'خدمات الترجمة',     N'Services de Traduction',    N'fas fa-language',       N'#C41E3A', NULL, 7, 1, GETUTCDATE()),
    (N'التأشيرات والسفر',  N'Visas et Voyage',           N'fas fa-passport',       N'#006233', NULL, 8, 1, GETUTCDATE());
END;
GO

-- ─── 3. الخدمات (Services) — 21 خدمة ─────────────────────
IF NOT EXISTS (SELECT 1 FROM [Services])
BEGIN
    DECLARE @c1 INT = (SELECT Id FROM [ServiceCategories] WHERE NameAr = N'التسجيل والدراسة');
    DECLARE @c2 INT = (SELECT Id FROM [ServiceCategories] WHERE NameAr = N'خدمات التشغيل');
    DECLARE @c3 INT = (SELECT Id FROM [ServiceCategories] WHERE NameAr = N'الوثائق الإدارية');
    DECLARE @c4 INT = (SELECT Id FROM [ServiceCategories] WHERE NameAr = N'خدمات السيارات');
    DECLARE @c5 INT = (SELECT Id FROM [ServiceCategories] WHERE NameAr = N'خدمات الشركات');
    DECLARE @c6 INT = (SELECT Id FROM [ServiceCategories] WHERE NameAr = N'الخدمات الرقمية');
    DECLARE @c7 INT = (SELECT Id FROM [ServiceCategories] WHERE NameAr = N'خدمات الترجمة');
    DECLARE @c8 INT = (SELECT Id FROM [ServiceCategories] WHERE NameAr = N'التأشيرات والسفر');

    INSERT INTO [Services]
        ([CategoryId],[NameAr],[NameFr],[Price],[EstimatedDays],[IsActive],[IsFeatured],
         [AllowOnlineRequest],[AllowAppointment],[SortOrder],[TotalRequests],[AverageRating],[CreatedAt])
    VALUES
    -- التسجيل والدراسة
    (@c1, N'التسجيل في OFPPT',                N'Inscription OFPPT',               150.00,  5, 1, 0, 1, 1, 1, 0, 0, GETUTCDATE()),
    (@c1, N'التسجيل في الجامعات المغربية',     N'Inscription Universités',         200.00,  7, 1, 0, 1, 1, 2, 0, 0, GETUTCDATE()),
    (@c1, N'التسجيل في مدارس التمريض',         N'Inscription Écoles Infirmiers',   180.00,  5, 1, 1, 1, 1, 3, 0, 0, GETUTCDATE()),
    -- خدمات التشغيل
    (@c2, N'التسجيل في ANAPEC',               N'Inscription ANAPEC',               80.00,  2, 1, 0, 1, 1, 1, 0, 0, GETUTCDATE()),
    (@c2, N'إعداد السيرة الذاتية CV',          N'Rédaction CV Professionnel',      100.00,  1, 1, 1, 1, 0, 2, 0, 0, GETUTCDATE()),
    (@c2, N'كتابة رسالة التحفيز',              N'Lettre de Motivation',             80.00,  1, 1, 0, 1, 0, 3, 0, 0, GETUTCDATE()),
    -- الوثائق الإدارية
    (@c3, N'طلب السجل العدلي',                 N'Casier Judiciaire',                50.00,  3, 1, 1, 1, 1, 1, 0, 0, GETUTCDATE()),
    (@c3, N'شهادة السكنى',                     N'Certificat de Résidence',          40.00,  2, 1, 0, 1, 1, 2, 0, 0, GETUTCDATE()),
    (@c3, N'عقد الازدياد',                     N'Acte de Naissance',                40.00,  3, 1, 0, 1, 1, 3, 0, 0, GETUTCDATE()),
    (@c3, N'طلب جواز السفر',                   N'Passeport Marocain',              100.00, 21, 1, 0, 1, 1, 4, 0, 0, GETUTCDATE()),
    -- خدمات السيارات
    (@c4, N'تحويل ملكية السيارة',              N'Transfert de Propriété',          300.00,  7, 1, 0, 1, 1, 1, 0, 0, GETUTCDATE()),
    (@c4, N'البطاقة الرمادية',                 N'Carte Grise',                     200.00,  5, 1, 0, 1, 1, 2, 0, 0, GETUTCDATE()),
    -- خدمات الشركات
    (@c5, N'إنشاء مقاولة',                    N'Création d''Entreprise',           500.00, 10, 1, 1, 1, 1, 1, 0, 0, GETUTCDATE()),
    (@c5, N'Auto-Entrepreneur',               N'Auto-Entrepreneur',                250.00,  5, 1, 0, 1, 1, 2, 0, 0, GETUTCDATE()),
    (@c5, N'التسجيل الضريبي (IF)',             N'Identifiant Fiscal',              200.00,  7, 1, 0, 1, 1, 3, 0, 0, GETUTCDATE()),
    -- الخدمات الرقمية
    (@c6, N'إنشاء موقع إلكتروني',              N'Création Site Web',              2000.00, 30, 1, 0, 1, 1, 1, 0, 0, GETUTCDATE()),
    (@c6, N'تصميم الشعار (Logo)',              N'Design Logo',                     500.00,  5, 1, 1, 1, 1, 2, 0, 0, GETUTCDATE()),
    -- خدمات الترجمة
    (@c7, N'ترجمة الوثائق الرسمية',            N'Traduction Documents Officiels',  150.00,  3, 1, 0, 1, 1, 1, 0, 0, GETUTCDATE()),
    (@c7, N'ترجمة الشهادات والدبلومات',         N'Traduction Diplômes',            200.00,  3, 1, 0, 1, 1, 2, 0, 0, GETUTCDATE()),
    -- التأشيرات والسفر
    (@c8, N'طلب تأشيرة شنغن',                 N'Visa Schengen',                   400.00, 30, 1, 1, 1, 1, 1, 0, 0, GETUTCDATE()),
    (@c8, N'حجز موعد السفارة',                 N'Rendez-vous Ambassade',           150.00,  7, 1, 0, 1, 1, 2, 0, 0, GETUTCDATE());
END;
GO

-- ─── 4. فئات المقالات (ArticleCategories) ──────────────────
IF NOT EXISTS (SELECT 1 FROM [ArticleCategories])
BEGIN
    INSERT INTO [ArticleCategories] ([NameAr], [NameFr], [Slug], [ColorHex], [IsActive]) VALUES
    (N'المستجدات الإدارية',   N'Actualités Admin',          N'actualites',     N'#C41E3A', 1),
    (N'فرص التشغيل',          N'Offres d''Emploi',          N'emploi',         N'#006233', 1),
    (N'التسجيلات الدراسية',   N'Inscriptions',              N'inscriptions',   N'#C41E3A', 1),
    (N'المنح الدراسية',        N'Bourses',                   N'bourses',        N'#006233', 1),
    (N'نصائح ريادة الأعمال',   N'Conseils Entrepreneuriat',  N'entrepreneuriat',N'#C41E3A', 1);
END;
GO

-- ─── 5. المقالات (Articles) — 3 مقالات ───────────────────
IF NOT EXISTS (SELECT 1 FROM [Articles])
BEGIN
    DECLARE @ac INT = (SELECT Id FROM [ArticleCategories] WHERE Slug = N'actualites');

    INSERT INTO [Articles]
        ([CategoryId],[TitleAr],[TitleFr],[Slug],[SummaryAr],[SummaryFr],
         [ContentAr],[ContentFr],[IsPublished],[IsFeatured],[ViewsCount],[CreatedAt],[PublishedAt])
    VALUES
    (@ac,
     N'فتح باب التسجيل في OFPPT للموسم 2026',
     N'Ouverture des inscriptions OFPPT 2026',
     N'inscription-ofppt-2026',
     N'أعلن المكتب الوطني للتكوين المهني عن فتح باب التسجيل للموسم التكويني 2026.',
     N'L''OFPPT annonce l''ouverture des inscriptions pour la saison 2026.',
     N'أعلن المكتب الوطني للتكوين المهني وإنعاش الشغل عن فتح باب التسجيل للموسم التكويني 2026 في أكثر من 500 تخصص مهني.',
     N'L''OFPPT annonce l''ouverture des inscriptions pour plus de 500 spécialités dans ses établissements à travers le Maroc.',
     1, 1, 125, DATEADD(DAY,-5,GETUTCDATE()), DATEADD(DAY,-5,GETUTCDATE())),

    (@ac,
     N'كيف تحصل على السجل العدلي بسهولة',
     N'Comment obtenir le casier judiciaire facilement',
     N'casier-judiciaire-2026',
     N'دليل شامل للحصول على السجل العدلي دون التنقل للمحاكم.',
     N'Guide complet pour obtenir le casier judiciaire sans se déplacer.',
     N'أصبح بإمكان المواطنين المغاربة طلب السجل العدلي عبر الإنترنت أو عبر وكلاء معتمدين من Najah Library.',
     N'Les citoyens marocains peuvent désormais demander leur casier judiciaire en ligne ou via des agents agréés Najah Library.',
     1, 0, 89, DATEADD(DAY,-3,GETUTCDATE()), DATEADD(DAY,-3,GETUTCDATE())),

    (@ac,
     N'خطوات إنشاء مقاولة في المغرب 2026',
     N'Étapes de création d''entreprise au Maroc 2026',
     N'creation-entreprise-2026',
     N'دليل عملي لإنشاء شركتك في المغرب: من الفكرة إلى الاعتراف القانوني.',
     N'Guide pratique pour créer votre entreprise au Maroc.',
     N'يعتبر المغرب من أفضل البيئات الاستثمارية في إفريقيا، ويمكن إنشاء مقاولة في يوم واحد عبر خدماتنا الرقمية.',
     N'Le Maroc est l''une des meilleures destinations d''investissement en Afrique, avec une création d''entreprise en une journée via nos services numériques.',
     1, 1, 203, DATEADD(DAY,-1,GETUTCDATE()), DATEADD(DAY,-1,GETUTCDATE()));
END;
GO

-- ─── 6. فئات المنتجات (ProductCategories) ──────────────────
IF NOT EXISTS (SELECT 1 FROM [ProductCategories])
BEGIN
    INSERT INTO [ProductCategories] ([NameAr], [NameFr], [IconClass], [ColorHex], [ImageUrl], [IsActive], [SortOrder]) VALUES
    (N'كتب تعليمية',      N'Livres Scolaires',      N'fas fa-book',           N'#C41E3A', N'https://images.unsplash.com/photo-1543002588-bfa74002ed7e?fit=crop&w=600&h=400&q=80', 1, 1),
    (N'أقلام ومستلزمات',  N'Stylos & Fournitures',  N'fas fa-pen',            N'#006233', N'https://images.unsplash.com/photo-1583485088034-697b5bc54ccd?fit=crop&w=600&h=400&q=80', 1, 2),
    (N'مناهج دراسية',     N'Manuels Scolaires',     N'fas fa-graduation-cap', N'#C09000', N'https://images.unsplash.com/photo-1532012197267-da84d127e765?fit=crop&w=600&h=400&q=80', 1, 3),
    (N'أدوات مكتبية',     N'Fournitures Bureau',    N'fas fa-pencil-ruler',   N'#0d6efd', N'https://images.unsplash.com/photo-1568871375463-a81b5b56f3a1?fit=crop&w=600&h=400&q=80', 1, 4);
END;
GO

-- ─── 7. المنتجات (Products) — 16 منتجاً ───────────────────
IF NOT EXISTS (SELECT 1 FROM [Products])
BEGIN
    DECLARE @p1 INT = (SELECT Id FROM [ProductCategories] WHERE NameAr = N'كتب تعليمية');
    DECLARE @p2 INT = (SELECT Id FROM [ProductCategories] WHERE NameAr = N'أقلام ومستلزمات');
    DECLARE @p3 INT = (SELECT Id FROM [ProductCategories] WHERE NameAr = N'مناهج دراسية');
    DECLARE @p4 INT = (SELECT Id FROM [ProductCategories] WHERE NameAr = N'أدوات مكتبية');

    INSERT INTO [Products]
        ([CategoryId],[NameAr],[NameFr],[DescriptionAr],[DescriptionFr],
         [Price],[DiscountedPrice],[StockQuantity],[ImageUrl],[Brand],
         [IsActive],[IsFeatured],[SortOrder],[TotalSales],[AverageRating],[CreatedAt])
    VALUES
    -- كتب تعليمية
    (@p1, N'كتاب الرياضيات - باكالوريا علوم', N'Mathématiques Bac Sciences',
     N'كتاب شامل لمادة الرياضيات لمستوى الباكالوريا علوم، يشمل جميع الدروس والتمارين المحلولة.',
     N'Manuel complet de Mathématiques pour le Bac Sciences, avec tous les cours et exercices résolus.',
     55.00, NULL, 120, N'https://images.unsplash.com/photo-1509062522246-3755977927d7?fit=crop&w=500&h=500&q=80',
     N'Dar Al Kotob', 1, 1, 1, 342, 4.5, GETUTCDATE()),

    (@p1, N'كتاب اللغة العربية - الثانوي', N'Langue Arabe - Secondaire',
     N'مرجع متكامل في تعليم اللغة العربية للمرحلة الثانوية مع تمارين تطبيقية.',
     N'Référence complète pour l''enseignement de l''Arabe au lycée avec exercices pratiques.',
     40.00, 35.00, 85, N'https://images.unsplash.com/photo-1544947950-fa07a98d237f?fit=crop&w=500&h=500&q=80',
     N'Maktabat Al Madrasa', 1, 0, 2, 198, 4.3, GETUTCDATE()),

    (@p1, N'قاموس عربي-فرنسي Larousse', N'Dictionnaire Arabe-Français Larousse',
     N'القاموس الشامل عربي-فرنسي من دار لاروس، يحتوي على أكثر من 60.000 مدخل.',
     N'Dictionnaire complet Arabe-Français Larousse, plus de 60 000 entrées.',
     145.00, NULL, 60, N'https://images.unsplash.com/photo-1481627834876-b7833e8f5570?fit=crop&w=500&h=500&q=80',
     N'Larousse', 1, 1, 3, 287, 4.7, GETUTCDATE()),

    (@p1, N'كتاب الإنجليزية - المستوى الأول', N'Anglais - Niveau Débutant',
     N'كتاب تعليم اللغة الإنجليزية للمبتدئين من إصدار دار أكسفورد.',
     N'Manuel d''apprentissage de l''Anglais pour débutants, édition Oxford.',
     65.00, 55.00, 95, N'https://images.unsplash.com/photo-1497633762265-9d179a990aa6?fit=crop&w=500&h=500&q=80',
     N'Oxford', 1, 0, 4, 156, 4.4, GETUTCDATE()),

    -- أقلام ومستلزمات
    (@p2, N'أقلام BIC كريستال (علبة 10)', N'Stylos BIC Cristal (Boîte 10)',
     N'الأقلام الكلاسيكية BIC كريستال، حبر أزرق، مثالية للكتابة اليومية.',
     N'Les stylos classiques BIC Cristal, encre bleue, idéaux pour l''écriture quotidienne.',
     28.00, NULL, 500, N'https://images.unsplash.com/photo-1583485088034-697b5bc54ccd?fit=crop&w=500&h=500&q=80',
     N'BIC', 1, 1, 1, 821, 4.8, GETUTCDATE()),

    (@p2, N'أقلام ملونة Stabilo (24 لون)', N'Crayons Stabilo (24 couleurs)',
     N'مجموعة أقلام التلوين Stabilo بـ 24 لوناً زاهياً للرسم والتلوين.',
     N'Set de crayons de couleur Stabilo avec 24 couleurs vives pour le dessin.',
     75.00, 65.00, 200, N'https://images.unsplash.com/photo-1456513080510-7bf3a84b82f8?fit=crop&w=500&h=500&q=80',
     N'Stabilo', 1, 0, 2, 445, 4.6, GETUTCDATE()),

    (@p2, N'ماركر Staedtler للتخطيط', N'Marqueurs Staedtler',
     N'أقلام ماركر احترافية Staedtler مثالية للعروض والرسم التقني.',
     N'Marqueurs professionnels Staedtler, idéaux pour les présentations et le dessin technique.',
     90.00, NULL, 150, N'https://images.unsplash.com/photo-1513542789411-b6a5d4f31634?fit=crop&w=500&h=500&q=80',
     N'Staedtler', 1, 0, 3, 312, 4.5, GETUTCDATE()),

    (@p2, N'أقلام رصاص Faber-Castell (علبة 12)', N'Crayons Faber-Castell (Boîte 12)',
     N'أقلام رصاص عالية الجودة من فابر-كاستل، متوفرة بدرجات مختلفة.',
     N'Crayons de haute qualité Faber-Castell, disponibles en différentes duretés.',
     35.00, NULL, 300, N'https://images.unsplash.com/photo-1585366119957-e9730b6d0f60?fit=crop&w=500&h=500&q=80',
     N'Faber-Castell', 1, 0, 4, 267, 4.7, GETUTCDATE()),

    -- مناهج دراسية
    (@p3, N'منهج الرياضيات - الثالث ثانوي', N'Programme Maths - 3ème Bac',
     N'المنهج الرسمي لمادة الرياضيات للسنة الثالثة ثانوي وفق برنامج وزارة التربية الوطنية.',
     N'Le programme officiel de Mathématiques pour la 3ème Bac selon le ministère de l''Éducation.',
     45.00, NULL, 200, N'https://images.unsplash.com/photo-1635070041078-e363dbe005cb?fit=crop&w=500&h=500&q=80',
     N'وزارة التربية الوطنية', 1, 1, 1, 534, 4.6, GETUTCDATE()),

    (@p3, N'منهج العلوم الطبيعية - باكالوريا', N'Sciences Naturelles - Bac',
     N'منهج العلوم الطبيعية للباكالوريا، يشمل الأحياء والجيولوجيا.',
     N'Programme de Sciences Naturelles pour le Bac, incluant Biologie et Géologie.',
     45.00, 40.00, 180, N'https://images.unsplash.com/photo-1532012197267-da84d127e765?fit=crop&w=500&h=500&q=80',
     N'وزارة التربية الوطنية', 1, 0, 2, 389, 4.5, GETUTCDATE()),

    (@p3, N'منهج الفيزياء والكيمياء', N'Physique-Chimie - Terminale',
     N'منهج الفيزياء والكيمياء للمرحلة النهائية وفق المقرر الرسمي.',
     N'Programme de Physique-Chimie Terminale selon le référentiel officiel.',
     40.00, NULL, 160, N'https://images.unsplash.com/photo-1532153975070-2e9ab71f1b14?fit=crop&w=500&h=500&q=80',
     N'وزارة التربية الوطنية', 1, 0, 3, 278, 4.4, GETUTCDATE()),

    (@p3, N'منهج التاريخ والجغرافيا - ثانوي', N'Histoire-Géographie - Lycée',
     N'منهج مادة التاريخ والجغرافيا للمستوى الثانوي التأهيلي.',
     N'Programme d''Histoire-Géographie pour le lycée qualifiant.',
     38.00, NULL, 140, N'https://images.unsplash.com/photo-1543002588-bfa74002ed7e?fit=crop&w=500&h=500&q=80',
     N'وزارة التربية الوطنية', 1, 0, 4, 201, 4.3, GETUTCDATE()),

    -- أدوات مكتبية
    (@p4, N'دفتر سبيرال A4 (200 ورقة)', N'Cahier Spirale A4 (200 pages)',
     N'دفتر سبيرال A4 من Clairefontaine، ورق عالي الجودة، 200 ورقة سطرية.',
     N'Cahier spirale A4 Clairefontaine, papier haute qualité, 200 pages lignées.',
     18.00, NULL, 800, N'https://images.unsplash.com/photo-1531346878377-a5be20888e57?fit=crop&w=500&h=500&q=80',
     N'Clairefontaine', 1, 1, 1, 1247, 4.9, GETUTCDATE()),

    (@p4, N'مقلمة مدرسية بلاستيكية', N'Trousse Scolaire Plastique',
     N'مقلمة بلاستيكية متينة من Maped، تتسع لجميع أدوات الكتابة.',
     N'Trousse plastique solide Maped, grande capacité pour tous les stylos.',
     22.00, 18.00, 350, N'https://images.unsplash.com/photo-1515378791036-0648a3ef77b2?fit=crop&w=500&h=500&q=80',
     N'Maped', 1, 0, 2, 567, 4.6, GETUTCDATE()),

    (@p4, N'مجموعة أدوات هندسية', N'Kit Géométrie Complet',
     N'مجموعة أدوات الهندسة الكاملة: مسطرة، مثلثات، منقلة، فرجار - من إنتاج Maped.',
     N'Kit géométrie complet Maped: règle, équerres, rapporteur, compas.',
     30.00, NULL, 250, N'https://images.unsplash.com/photo-1568871375463-a81b5b56f3a1?fit=crop&w=500&h=500&q=80',
     N'Maped', 1, 0, 3, 423, 4.5, GETUTCDATE()),

    (@p4, N'حقيبة مدرسية (أسود/رمادي)', N'Sac à Dos Scolaire (Noir/Gris)',
     N'حقيبة مدرسية عصرية من Eastpak، خامة متينة، حجم كبير، مناسبة لجميع المراحل الدراسية.',
     N'Sac à dos scolaire moderne Eastpak, matériau résistant, grande capacité.',
     220.00, 185.00, 75, N'https://images.unsplash.com/photo-1580894912989-0bc892f4efd0?fit=crop&w=500&h=500&q=80',
     N'Eastpak', 1, 1, 4, 189, 4.7, GETUTCDATE());
END;
GO

-- ─── 8. فئة وخدمات الشعبي كاش (Chaabi Cash) ──────────────
IF NOT EXISTS (SELECT 1 FROM [ServiceCategories] WHERE NameAr = N'خدمات الشعبي كاش')
BEGIN
    INSERT INTO [ServiceCategories]
        ([NameAr],[NameFr],[DescriptionAr],[DescriptionFr],[IconClass],[ColorHex],[ImageUrl],[SortOrder],[IsActive],[CreatedAt])
    VALUES
    (N'خدمات الشعبي كاش', N'Services Chaabi Cash',
     N'خدمات مالية ومعاملات حكومية عبر شبكة الشعبي كاش — تحويل الأموال، الفواتير، الضرائب، التذاكر وأكثر.',
     N'Services financiers et administratifs via le réseau Chaabi Cash — transferts, factures, impôts, billets et plus.',
     N'fas fa-money-bill-wave', N'#C09000', NULL, 9, 1, GETUTCDATE());
END;
GO

IF NOT EXISTS (SELECT 1 FROM [Services] WHERE NameAr = N'تحويل الأموال الوطني')
BEGIN
    DECLARE @chaabiId INT = (SELECT Id FROM [ServiceCategories] WHERE NameAr = N'خدمات الشعبي كاش');

    INSERT INTO [Services]
        ([CategoryId],[NameAr],[NameFr],[DescriptionAr],[DescriptionFr],[RequiredDocumentsAr],
         [Price],[EstimatedDays],[IsActive],[IsFeatured],[AllowOnlineRequest],[AllowAppointment],
         [SortOrder],[TotalRequests],[AverageRating],[CreatedAt])
    VALUES
    -- 1. تحويل الأموال
    (@chaabiId,
     N'تحويل الأموال الوطني', N'Transfert National',
     N'إرسال واستلام الأموال داخل المغرب في الوقت الحقيقي وبدون حساب بنكي.',
     N'Envoi et réception d''argent à travers le Maroc en temps réel, sans compte bancaire.',
     N'- البطاقة الوطنية أو وثيقة هوية سارية المفعول',
     30.00, 0, 1, 1, 1, 0, 1, 0, 0, GETUTCDATE()),

    (@chaabiId,
     N'استقبال التحويلات الدولية', N'Réception Transferts Internationaux',
     N'استلام الأموال المرسلة من الخارج عبر Western Union، MoneyGram وشركاء آخرين.',
     N'Réception des fonds envoyés depuis l''étranger via Western Union, MoneyGram et autres partenaires.',
     N'- البطاقة الوطنية' + CHAR(10) + N'- رقم المرجع (MTCN / Reference Number)',
     30.00, 0, 1, 1, 1, 0, 2, 0, 0, GETUTCDATE()),

    -- 2. صرف العملات
    (@chaabiId,
     N'صرف العملات الأجنبية', N'Change de Devises',
     N'تغيير العملات الأجنبية مقابل الدرهم المغربي في الوكالات المعتمدة.',
     N'Échange de devises étrangères contre le Dirham marocain dans les agences agréées.',
     N'- البطاقة الوطنية أو جواز السفر',
     20.00, 0, 1, 0, 1, 0, 3, 0, 0, GETUTCDATE()),

    -- 3. فواتير
    (@chaabiId,
     N'أداء فواتير الماء والكهرباء', N'Paiement Factures Eau & Électricité',
     N'دفع فواتير ONEE، Lydec، Redal، Radeema وغيرها من الشركات الوطنية والمحلية.',
     N'Paiement des factures ONEE, Lydec, Redal, Radeema et autres distributeurs.',
     N'- رقم الحساب أو رقم الفاتورة',
     10.00, 0, 1, 1, 1, 0, 4, 0, 0, GETUTCDATE()),

    (@chaabiId,
     N'أداء فواتير الاتصالات وتعبئة الرصيد', N'Factures Télécom & Recharge',
     N'دفع فواتير وتعبئة رصيد Maroc Telecom، Orange وInwi.',
     N'Paiement de factures et recharge Maroc Telecom, Orange et Inwi.',
     N'- رقم الهاتف أو رقم الحساب',
     5.00, 0, 1, 0, 1, 0, 5, 0, 0, GETUTCDATE()),

    -- 4. ضرائب ورسوم حكومية
    (@chaabiId,
     N'أداء الضريبة السنوية على السيارات (Vignette)', N'Vignette Automobile',
     N'دفع الضريبة السنوية للسيارات (Vignette) لدى وكالات الشعبي كاش.',
     N'Paiement de la vignette automobile annuelle dans les agences Chaabi Cash.',
     N'- البطاقة الرمادية للسيارة' + CHAR(10) + N'- البطاقة الوطنية',
     50.00, 1, 1, 1, 1, 0, 6, 0, 0, GETUTCDATE()),

    (@chaabiId,
     N'أداء الضرائب والرسوم (DGI / الجمارك)', N'Impôts & Taxes DGI / Douanes',
     N'تسديد مختلف الضرائب والرسوم التابعة للمديرية العامة للضرائب وإدارة الجمارك.',
     N'Règlement des impôts et taxes de la DGI et de l''Administration des Douanes.',
     N'- رقم المعرف الضريبي (IF)' + CHAR(10) + N'- إشعار الأداء',
     50.00, 1, 1, 0, 1, 0, 7, 0, 0, GETUTCDATE()),

    (@chaabiId,
     N'أداء مستحقات المحافظة العقارية', N'Droits Conservation Foncière',
     N'تسديد رسوم التسجيل المستحقة للمحافظة العقارية.',
     N'Paiement des droits d''enregistrement auprès de la Conservation Foncière.',
     N'- رقم الملف العقاري' + CHAR(10) + N'- إشعار الأداء',
     100.00, 2, 1, 0, 1, 1, 8, 0, 0, GETUTCDATE()),

    -- 5. نقل وتنقل
    (@chaabiId,
     N'شراء تذاكر ONCF (القطار)', N'Billets ONCF (Train)',
     N'اقتناء تذاكر السفر بالقطار عبر المكتب الوطني للسكك الحديدية.',
     N'Achat de billets de train auprès de l''Office National des Chemins de Fer.',
     N'- البطاقة الوطنية' + CHAR(10) + N'- تحديد محطة الانطلاق والوجهة والتاريخ',
     10.00, 0, 1, 1, 1, 0, 9, 0, 0, GETUTCDATE()),

    (@chaabiId,
     N'شراء تذاكر CTM / Supratours (الحافلة)', N'Billets CTM / Supratours',
     N'شراء تذاكر سفر شركة CTM وSupratours للنقل بين المدن.',
     N'Achat de billets CTM et Supratours pour le transport interurbain.',
     N'- البطاقة الوطنية' + CHAR(10) + N'- تحديد محطة الانطلاق والوجهة والتاريخ',
     10.00, 0, 1, 0, 1, 0, 10, 0, 0, GETUTCDATE()),

    (@chaabiId,
     N'تعبئة جواز المرور (Pass Jawaz)', N'Recharge Pass Jawaz',
     N'إعادة تعبئة رصيد جواز المرور للطرق السيارة (Pass Jawaz).',
     N'Rechargement du solde du Pass Jawaz pour les autoroutes.',
     N'- رقم الجواز (Pass Jawaz)',
     10.00, 0, 1, 0, 1, 0, 11, 0, 0, GETUTCDATE()),

    -- 6. تأمينات واجتماعية
    (@chaabiId,
     N'اشتراكات الضمان الاجتماعي (CNSS)', N'Cotisations CNSS',
     N'أداء واجبات الاشتراك والتسجيل لدى الصندوق الوطني للضمان الاجتماعي.',
     N'Règlement des cotisations et frais d''inscription à la CNSS.',
     N'- رقم الانتساب في CNSS' + CHAR(10) + N'- كشف الاشتراكات',
     30.00, 1, 1, 0, 1, 0, 12, 0, 0, GETUTCDATE()),

    (@chaabiId,
     N'دفع رسوم واشتراكات التأمين', N'Paiement Assurances',
     N'دفع أقساط ورسوم اشتراكات شركات التأمين المتعاملة مع شبكة الشعبي كاش.',
     N'Paiement des primes et cotisations des compagnies d''assurance partenaires.',
     N'- رقم عقد التأمين' + CHAR(10) + N'- إشعار القسط',
     50.00, 1, 1, 0, 1, 0, 13, 0, 0, GETUTCDATE()),

    -- 7. Chaabi Pay
    (@chaabiId,
     N'خدمات Chaabi Pay (سحب وإيداع)', N'Services Chaabi Pay (Retrait / Dépôt)',
     N'دعم عمليات السحب والإيداع المرتبطة بمحفظة Chaabi Pay الإلكترونية دون الحاجة لحساب بنكي.',
     N'Assistance pour les opérations de retrait et de dépôt liées au portefeuille électronique Chaabi Pay.',
     N'- البطاقة الوطنية' + CHAR(10) + N'- رقم الهاتف المرتبط بـ Chaabi Pay',
     10.00, 0, 1, 1, 1, 0, 14, 0, 0, GETUTCDATE());
END;
GO

-- ============================================================
PRINT N'';
PRINT N'✅ تم إعداد قاعدة البيانات NajahLibraryDb بنجاح!';
PRINT N'';
PRINT N'📊 البيانات المُضافة:';
PRINT N'   • 3  أدوار (Roles)';
PRINT N'   • 9  فئات خدمات (ServiceCategories)';
PRINT N'   • 35 خدمة (Services) — منها 14 للشعبي كاش';
PRINT N'   • 5  فئات مقالات (ArticleCategories)';
PRINT N'   • 3  مقالات (Articles)';
PRINT N'   • 4  فئات منتجات (ProductCategories)';
PRINT N'   • 16 منتج (Products)';
PRINT N'';
PRINT N'👤 المستخدمون والطلبات: شغّل التطبيق مرة واحدة';
PRINT N'   لإنشاء الحسابات تلقائياً عبر DataSeeder:';
PRINT N'   Admin    → admin@najahlib.ma / Admin@123456';
PRINT N'   Employee → employe@najahlib.ma / Employe@123456';
PRINT N'   Clients  → youssef@gmail.com / Client@123456';
PRINT N'';
PRINT N'✓ الملف جاهز — نفّذه في SSMS أو Azure Data Studio';
GO

