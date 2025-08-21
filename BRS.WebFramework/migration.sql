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
GO

CREATE TABLE [Priorities] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Priorities] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [ProjectStatuses] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_ProjectStatuses] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Roles] (
    [Id] int NOT NULL IDENTITY,
    [Type] nvarchar(50) NOT NULL,
    [Description] nvarchar(200) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT ((sysutcdatetime())),
    [UpdatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [StoryStatuses] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_StoryStatuses] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Projects] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [ProjectStatusId] int NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Projects] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Projects_ProjectStatuses_ProjectStatusId] FOREIGN KEY ([ProjectStatusId]) REFERENCES [ProjectStatuses] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Users] (
    [user_id] int NOT NULL IDENTITY,
    [email] nvarchar(100) NOT NULL,
    [password] nvarchar(255) NOT NULL,
    [role_id] int NOT NULL,
    [Username] nvarchar(max) NOT NULL,
    [fname] nvarchar(50) NOT NULL,
    [lname] nvarchar(50) NOT NULL,
    [ProfilePicturePath] nvarchar(max) NULL,
    [is_deleted] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [created_at] datetime2(0) NOT NULL DEFAULT ((sysutcdatetime())),
    [UpdatedBy] nvarchar(max) NULL,
    [updated_at] datetime2(0) NULL DEFAULT ((sysutcdatetime())),
    CONSTRAINT [PK_Users] PRIMARY KEY ([user_id]),
    CONSTRAINT [FK_Users_Roles_role_id] FOREIGN KEY ([role_id]) REFERENCES [Roles] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Stories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [ProjectId] int NOT NULL,
    [StatusId] int NOT NULL,
    CONSTRAINT [PK_Stories] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Stories_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [Projects] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Stories_StoryStatuses_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [StoryStatuses] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ProjectMembers] (
    [Id] int NOT NULL IDENTITY,
    [ProjectId] int NOT NULL,
    [UserId] int NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_ProjectMembers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProjectMembers_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [Projects] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ProjectMembers_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([user_id]) ON DELETE CASCADE
);
GO

CREATE TABLE [RefreshTokens] (
    [Id] nvarchar(450) NOT NULL,
    [token] nvarchar(500) NOT NULL,
    [user_id] int NOT NULL,
    [expiry_date] datetime2(0) NOT NULL,
    [is_used] bit NOT NULL,
    [is_revoked] bit NOT NULL,
    [created_date] datetime2(0) NOT NULL DEFAULT ((sysutcdatetime())),
    [revoked_date] datetime2(0) NULL,
    [revoked_by] nvarchar(500) NULL,
    [replaced_by_token] nvarchar(500) NULL,
    [reason_revoked] nvarchar(500) NULL,
    CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RefreshTokens_Users] FOREIGN KEY ([user_id]) REFERENCES [Users] ([user_id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Tasks] (
    [Id] int NOT NULL IDENTITY,
    [StoryId] int NOT NULL,
    [UserId] int NOT NULL,
    [PriorityId] int NOT NULL,
    [ProjectStatusId] int NOT NULL,
    [Title] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [DurationDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Tasks] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Tasks_Priorities_PriorityId] FOREIGN KEY ([PriorityId]) REFERENCES [Priorities] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Tasks_ProjectStatuses_ProjectStatusId] FOREIGN KEY ([ProjectStatusId]) REFERENCES [ProjectStatuses] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Tasks_Stories_StoryId] FOREIGN KEY ([StoryId]) REFERENCES [Stories] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Tasks_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([user_id]) ON DELETE NO ACTION
);
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Name', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[Priorities]'))
    SET IDENTITY_INSERT [Priorities] ON;
INSERT INTO [Priorities] ([Id], [CreatedAt], [CreatedBy], [Name], [UpdatedAt], [UpdatedBy])
VALUES (1, '2025-08-13T00:00:00.0000000', NULL, N'High', NULL, NULL),
(2, '2025-08-13T00:00:00.0000000', NULL, N'Medium', NULL, NULL),
(3, '2025-08-13T00:00:00.0000000', NULL, N'Low', NULL, NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Name', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[Priorities]'))
    SET IDENTITY_INSERT [Priorities] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Name', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[ProjectStatuses]'))
    SET IDENTITY_INSERT [ProjectStatuses] ON;
INSERT INTO [ProjectStatuses] ([Id], [CreatedAt], [CreatedBy], [Name], [UpdatedAt], [UpdatedBy])
VALUES (1, '2025-08-18T00:00:00.0000000', NULL, N'Delivered', NULL, NULL),
(2, '2025-08-18T00:00:00.0000000', NULL, N'In Progress', NULL, NULL),
(3, '2025-08-18T00:00:00.0000000', NULL, N'Canceled', NULL, NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Name', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[ProjectStatuses]'))
    SET IDENTITY_INSERT [ProjectStatuses] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Description', N'Type', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[Roles]'))
    SET IDENTITY_INSERT [Roles] ON;
INSERT INTO [Roles] ([Id], [CreatedAt], [CreatedBy], [Description], [Type], [UpdatedAt], [UpdatedBy])
VALUES (1, '2025-08-18T00:00:00.0000000', NULL, N'Administrator role with full access', N'Admin', NULL, NULL),
(2, '2025-08-18T00:00:00.0000000', NULL, N'Developer role - Standard role', N'(Developer', NULL, NULL),
(3, '2025-08-18T00:00:00.0000000', NULL, N' Tester role', N'Tester', NULL, NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Description', N'Type', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[Roles]'))
    SET IDENTITY_INSERT [Roles] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[StoryStatuses]'))
    SET IDENTITY_INSERT [StoryStatuses] ON;
INSERT INTO [StoryStatuses] ([Id], [Name])
VALUES (1, N'New'),
(2, N'In Progress'),
(3, N'Completed');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[StoryStatuses]'))
    SET IDENTITY_INSERT [StoryStatuses] OFF;
GO

CREATE UNIQUE INDEX [IX_ProjectMembers_ProjectId_UserId] ON [ProjectMembers] ([ProjectId], [UserId]);
GO

CREATE INDEX [IX_ProjectMembers_UserId] ON [ProjectMembers] ([UserId]);
GO

CREATE INDEX [IX_Projects_ProjectStatusId] ON [Projects] ([ProjectStatusId]);
GO

CREATE INDEX [IX_RefreshTokens_user_id] ON [RefreshTokens] ([user_id]);
GO

CREATE INDEX [IX_Stories_ProjectId] ON [Stories] ([ProjectId]);
GO

CREATE INDEX [IX_Stories_StatusId] ON [Stories] ([StatusId]);
GO

CREATE INDEX [IX_Tasks_PriorityId] ON [Tasks] ([PriorityId]);
GO

CREATE INDEX [IX_Tasks_ProjectStatusId] ON [Tasks] ([ProjectStatusId]);
GO

CREATE INDEX [IX_Tasks_StoryId] ON [Tasks] ([StoryId]);
GO

CREATE INDEX [IX_Tasks_UserId] ON [Tasks] ([UserId]);
GO

CREATE INDEX [IX_Users_role_id] ON [Users] ([role_id]);
GO

CREATE UNIQUE INDEX [UQ_Users_Email] ON [Users] ([email]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250818114549_init', N'8.0.18');
GO

COMMIT;
GO

