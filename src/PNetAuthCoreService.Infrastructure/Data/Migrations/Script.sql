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
CREATE TABLE [AuditLogs] (
    [Id] int NOT NULL IDENTITY,
    [TableName] varchar(255) NOT NULL,
    [RecordId] int NOT NULL,
    [Code] varchar(10) NOT NULL,
    [Operation] varchar(100) NOT NULL,
    [UserName] varchar(100) NOT NULL,
    [OperationDate] datetime2 NOT NULL,
    [OldValues] varchar(max) NULL,
    [NewValues] varchar(max) NULL,
    [TransactionID] uniqueidentifier NULL,
    CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])
);

CREATE TABLE [PNetSystems] (
    [Id] int NOT NULL IDENTITY,
    [IsDeleted] bit NOT NULL,
    [Name] varchar(100) NOT NULL,
    [Description] varchar(500) NULL,
    [SystemXApiKey] varchar(256) NOT NULL,
    [SystemCode] varchar(10) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdateAt] datetime2 NULL,
    [IsEnabled] bit NOT NULL,
    CONSTRAINT [PK_PNetSystems] PRIMARY KEY ([Id])
);

CREATE TABLE [ProcessItems] (
    [Id] int NOT NULL IDENTITY,
    [Origin] nvarchar(max) NOT NULL,
    [ProcessDescription] nvarchar(max) NOT NULL,
    [PGR_Status] int NOT NULL,
    [Centralized_Status] int NOT NULL,
    [StartTime] time NOT NULL,
    [EndTime] time NULL,
    [PGR_TRX_Amount] int NOT NULL,
    [Centralized_TRX_Amount] int NOT NULL,
    [Note] nvarchar(max) NOT NULL,
    [Priority] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [Done] bit NOT NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_ProcessItems] PRIMARY KEY ([Id])
);

CREATE TABLE [UserStates] (
    [Id] int NOT NULL IDENTITY,
    [Name] varchar(100) NOT NULL,
    [Description] varchar(500) NOT NULL,
    [SecmanStatesId] int NULL,
    [IsEnabled] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdateAt] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_UserStates] PRIMARY KEY ([Id])
);

CREATE TABLE [Profiles] (
    [Id] int NOT NULL IDENTITY,
    [Name] varchar(100) NOT NULL,
    [Description] varchar(500) NULL,
    [DateFrom] datetime2 NOT NULL,
    [DateTo] datetime2 NULL,
    [PNetSystemId] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdateAt] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_Profiles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Profiles_PNetSystems_PNetSystemId] FOREIGN KEY ([PNetSystemId]) REFERENCES [PNetSystems] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Roles] (
    [Id] int NOT NULL IDENTITY,
    [Name] varchar(100) NOT NULL,
    [Code] varchar(10) NOT NULL,
    [Description] varchar(500) NULL,
    [DateFrom] datetime2 NOT NULL,
    [DateTo] datetime2 NULL,
    [PNetSystemId] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdateAt] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Roles_PNetSystems_PNetSystemId] FOREIGN KEY ([PNetSystemId]) REFERENCES [PNetSystems] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [UserName] varchar(100) NOT NULL,
    [Email] varchar(150) NOT NULL,
    [FullName] varchar(250) NOT NULL,
    [IsInternal] bit NOT NULL,
    [UserStatesId] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdateAt] datetime2 NULL,
    [IsRoot] bit NOT NULL DEFAULT CAST(0 AS bit),
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Users_UserStates_UserStatesId] FOREIGN KEY ([UserStatesId]) REFERENCES [UserStates] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ProfilesRoles] (
    [Id] int NOT NULL IDENTITY,
    [ProfileId] int NOT NULL,
    [RoleId] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_ProfilesRoles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProfilesRoles_Profiles_ProfileId] FOREIGN KEY ([ProfileId]) REFERENCES [Profiles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ProfilesRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [UsersPNetSystems] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [PNetSystemId] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_UsersPNetSystems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UsersPNetSystems_PNetSystems_PNetSystemId] FOREIGN KEY ([PNetSystemId]) REFERENCES [PNetSystems] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UsersPNetSystems_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [UserStatusHistory] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [UserStateId] int NOT NULL,
    [HistoryDate] datetime2 NOT NULL,
    [Operator] varchar(100) NOT NULL,
    [Comment] varchar(500) NULL,
    CONSTRAINT [PK_UserStatusHistory] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserStatusHistory_UserStates_UserStateId] FOREIGN KEY ([UserStateId]) REFERENCES [UserStates] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_UserStatusHistory_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [UsersPNetSystemsProfiles] (
    [Id] int NOT NULL IDENTITY,
    [UserPNetSystemId] int NOT NULL,
    [ProfileId] int NOT NULL,
    [DateFrom] datetime2 NOT NULL,
    [DateTo] datetime2 NULL,
    [AssignmentDate] datetime2 NOT NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_UsersPNetSystemsProfiles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UsersPNetSystemsProfiles_Profiles_ProfileId] FOREIGN KEY ([ProfileId]) REFERENCES [Profiles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UsersPNetSystemsProfiles_UsersPNetSystems_UserPNetSystemId] FOREIGN KEY ([UserPNetSystemId]) REFERENCES [UsersPNetSystems] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Profiles_PNetSystemId] ON [Profiles] ([PNetSystemId]);

CREATE INDEX [IX_ProfilesRoles_ProfileId_RoleId] ON [ProfilesRoles] ([ProfileId], [RoleId]);

CREATE INDEX [IX_ProfilesRoles_RoleId] ON [ProfilesRoles] ([RoleId]);

CREATE INDEX [IX_Roles_PNetSystemId] ON [Roles] ([PNetSystemId]);

CREATE INDEX [IX_Users_UserStatesId] ON [Users] ([UserStatesId]);

CREATE INDEX [IX_UsersPNetSystems_PNetSystemId] ON [UsersPNetSystems] ([PNetSystemId]);

CREATE INDEX [IX_UsersPNetSystems_UserId] ON [UsersPNetSystems] ([UserId]);

CREATE INDEX [IX_UsersPNetSystemsProfiles_ProfileId] ON [UsersPNetSystemsProfiles] ([ProfileId]);

CREATE INDEX [IX_UsersPNetSystemsProfiles_UserPNetSystemId] ON [UsersPNetSystemsProfiles] ([UserPNetSystemId]);

CREATE INDEX [IX_UserStatusHistory_UserId] ON [UserStatusHistory] ([UserId]);

CREATE INDEX [IX_UserStatusHistory_UserStateId] ON [UserStatusHistory] ([UserStateId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250901175245_InitialCreate', N'9.0.5');

COMMIT;
GO

