-- Bank System - SQL Server initial schema (Phase 3 baseline)
-- System of record: identity, customers, bank account metadata, KYC metadata, audit/config, integration outbox.
-- Financial ledger/balances are authoritative in PostgreSQL.

CREATE TABLE dbo.Users (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Email NVARCHAR(256) NOT NULL,
    NormalizedEmail NVARCHAR(256) NOT NULL,
    PasswordHash NVARCHAR(512) NOT NULL,
    PhoneNumber NVARCHAR(32) NULL,
    Status INT NOT NULL,
    EmailConfirmed BIT NOT NULL CONSTRAINT DF_Users_EmailConfirmed DEFAULT(0),
    MfaEnabled BIT NOT NULL CONSTRAINT DF_Users_MfaEnabled DEFAULT(0),
    MfaSecretProtected NVARCHAR(1024) NULL,
    FailedLoginCount INT NOT NULL CONSTRAINT DF_Users_FailedLoginCount DEFAULT(0),
    LockoutEndUtc DATETIME2 NULL,
    LastLoginAtUtc DATETIME2 NULL,
    CustomerId UNIQUEIDENTIFIER NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NULL
);
CREATE UNIQUE INDEX UX_Users_NormalizedEmail ON dbo.Users(NormalizedEmail);

CREATE TABLE dbo.Roles (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    NormalizedName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NULL
);
CREATE UNIQUE INDEX UX_Roles_NormalizedName ON dbo.Roles(NormalizedName);

CREATE TABLE dbo.Permissions (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Permissions PRIMARY KEY,
    Code NVARCHAR(150) NOT NULL,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500) NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NULL
);
CREATE UNIQUE INDEX UX_Permissions_Code ON dbo.Permissions(Code);

CREATE TABLE dbo.UserRoles (
    UserId UNIQUEIDENTIFIER NOT NULL,
    RoleId UNIQUEIDENTIFIER NOT NULL,
    AssignedAtUtc DATETIME2 NOT NULL,
    CONSTRAINT PK_UserRoles PRIMARY KEY (UserId, RoleId),
    CONSTRAINT FK_UserRoles_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE,
    CONSTRAINT FK_UserRoles_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(Id) ON DELETE CASCADE
);

CREATE TABLE dbo.RolePermissions (
    RoleId UNIQUEIDENTIFIER NOT NULL,
    PermissionId UNIQUEIDENTIFIER NOT NULL,
    GrantedAtUtc DATETIME2 NOT NULL,
    CONSTRAINT PK_RolePermissions PRIMARY KEY (RoleId, PermissionId),
    CONSTRAINT FK_RolePermissions_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(Id) ON DELETE CASCADE,
    CONSTRAINT FK_RolePermissions_Permissions FOREIGN KEY (PermissionId) REFERENCES dbo.Permissions(Id) ON DELETE CASCADE
);

CREATE TABLE dbo.RefreshTokens (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_RefreshTokens PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL,
    TokenHash NVARCHAR(256) NOT NULL,
    DeviceId NVARCHAR(128) NULL,
    ExpiresAtUtc DATETIME2 NOT NULL,
    RevokedAtUtc DATETIME2 NULL,
    ReplacedByTokenHash NVARCHAR(256) NULL,
    CreatedByIp NVARCHAR(64) NULL,
    RevokedByIp NVARCHAR(64) NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NULL,
    CONSTRAINT FK_RefreshTokens_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE
);
CREATE UNIQUE INDEX UX_RefreshTokens_TokenHash ON dbo.RefreshTokens(TokenHash);
CREATE INDEX IX_RefreshTokens_UserId_ExpiresAtUtc ON dbo.RefreshTokens(UserId, ExpiresAtUtc);

CREATE TABLE dbo.Customers (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL,
    CustomerNumber NVARCHAR(32) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    DateOfBirth DATE NULL,
    KycStatus INT NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Customers_IsActive DEFAULT(1),
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NULL,
    CONSTRAINT FK_Customers_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id)
);
CREATE UNIQUE INDEX UX_Customers_UserId ON dbo.Customers(UserId);
CREATE UNIQUE INDEX UX_Customers_CustomerNumber ON dbo.Customers(CustomerNumber);

CREATE TABLE dbo.CustomerProfiles (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_CustomerProfiles PRIMARY KEY,
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    AddressLine1 NVARCHAR(200) NULL,
    AddressLine2 NVARCHAR(200) NULL,
    City NVARCHAR(100) NULL,
    State NVARCHAR(100) NULL,
    PostalCode NVARCHAR(20) NULL,
    CountryCode NVARCHAR(3) NULL,
    Nationality NVARCHAR(100) NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NULL,
    CONSTRAINT FK_CustomerProfiles_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(Id) ON DELETE CASCADE
);
CREATE UNIQUE INDEX UX_CustomerProfiles_CustomerId ON dbo.CustomerProfiles(CustomerId);

CREATE TABLE dbo.BankAccounts (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_BankAccounts PRIMARY KEY,
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    AccountNumber NVARCHAR(32) NOT NULL,
    AccountType INT NOT NULL,
    Currency NVARCHAR(3) NOT NULL,
    Status INT NOT NULL,
    DailyTransferLimit DECIMAL(19,4) NOT NULL,
    PerTransactionLimit DECIMAL(19,4) NOT NULL,
    LedgerProvisionedAtUtc DATETIME2 NULL,
    ClosedAtUtc DATETIME2 NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NULL,
    CONSTRAINT FK_BankAccounts_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(Id),
    CONSTRAINT CK_BankAccounts_DailyTransferLimit CHECK (DailyTransferLimit >= 0),
    CONSTRAINT CK_BankAccounts_PerTransactionLimit CHECK (PerTransactionLimit >= 0)
);
CREATE UNIQUE INDEX UX_BankAccounts_AccountNumber ON dbo.BankAccounts(AccountNumber);
CREATE INDEX IX_BankAccounts_CustomerId_Status ON dbo.BankAccounts(CustomerId, Status);

CREATE TABLE dbo.AccountBalanceSnapshots (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_AccountBalanceSnapshots PRIMARY KEY,
    BankAccountId UNIQUEIDENTIFIER NOT NULL,
    AvailableBalance DECIMAL(19,4) NOT NULL,
    LedgerBalance DECIMAL(19,4) NOT NULL,
    AsOfUtc DATETIME2 NOT NULL,
    SourceEventId NVARCHAR(100) NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NULL,
    CONSTRAINT FK_AccountBalanceSnapshots_BankAccounts FOREIGN KEY (BankAccountId) REFERENCES dbo.BankAccounts(Id) ON DELETE CASCADE
);
CREATE UNIQUE INDEX UX_AccountBalanceSnapshots_BankAccountId ON dbo.AccountBalanceSnapshots(BankAccountId);

CREATE TABLE dbo.KycVerifications (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_KycVerifications PRIMARY KEY,
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    Provider NVARCHAR(50) NOT NULL,
    ProviderSessionId NVARCHAR(128) NULL,
    ProviderWorkflowId NVARCHAR(128) NULL,
    Status INT NOT NULL,
    ReasonCode NVARCHAR(100) NULL,
    FailureReason NVARCHAR(1000) NULL,
    SubmittedAtUtc DATETIME2 NULL,
    DecidedAtUtc DATETIME2 NULL,
    LastProviderEventId NVARCHAR(128) NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NULL,
    CONSTRAINT FK_KycVerifications_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(Id) ON DELETE CASCADE
);
CREATE INDEX IX_KycVerifications_CustomerId_CreatedAtUtc ON dbo.KycVerifications(CustomerId, CreatedAtUtc);
CREATE INDEX IX_KycVerifications_ProviderSessionId ON dbo.KycVerifications(ProviderSessionId);

CREATE TABLE dbo.KycWebhookEvents (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_KycWebhookEvents PRIMARY KEY,
    Provider NVARCHAR(50) NOT NULL,
    ProviderEventId NVARCHAR(128) NOT NULL,
    ProviderSessionId NVARCHAR(128) NULL,
    SignatureValid BIT NOT NULL,
    ReceivedAtUtc DATETIME2 NOT NULL,
    ProcessedAtUtc DATETIME2 NULL,
    PayloadHash NVARCHAR(128) NULL,
    PayloadJson NVARCHAR(MAX) NULL,
    ProcessingError NVARCHAR(2000) NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NULL
);
CREATE UNIQUE INDEX UX_KycWebhookEvents_Provider_EventId ON dbo.KycWebhookEvents(Provider, ProviderEventId);

CREATE TABLE dbo.AuditLogs (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_AuditLogs PRIMARY KEY,
    ActorUserId UNIQUEIDENTIFIER NULL,
    Action NVARCHAR(200) NOT NULL,
    EntityType NVARCHAR(100) NOT NULL,
    EntityId NVARCHAR(100) NULL,
    CorrelationId NVARCHAR(100) NULL,
    IpAddress NVARCHAR(64) NULL,
    UserAgent NVARCHAR(512) NULL,
    MetadataJson NVARCHAR(MAX) NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NULL
);
CREATE INDEX IX_AuditLogs_CreatedAtUtc ON dbo.AuditLogs(CreatedAtUtc);
CREATE INDEX IX_AuditLogs_EntityType_EntityId ON dbo.AuditLogs(EntityType, EntityId);

CREATE TABLE dbo.OutboxMessages (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_OutboxMessages PRIMARY KEY,
    EventType NVARCHAR(200) NOT NULL,
    AggregateType NVARCHAR(100) NOT NULL,
    AggregateId NVARCHAR(100) NOT NULL,
    PayloadJson NVARCHAR(MAX) NOT NULL,
    OccurredAtUtc DATETIME2 NOT NULL,
    DispatchedAtUtc DATETIME2 NULL,
    AttemptCount INT NOT NULL CONSTRAINT DF_OutboxMessages_AttemptCount DEFAULT(0),
    LastError NVARCHAR(2000) NULL,
    Status NVARCHAR(30) NOT NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NULL
);
CREATE INDEX IX_OutboxMessages_Status_OccurredAtUtc ON dbo.OutboxMessages(Status, OccurredAtUtc);

CREATE TABLE dbo.SystemSettings (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_SystemSettings PRIMARY KEY,
    [Key] NVARCHAR(200) NOT NULL,
    [Value] NVARCHAR(4000) NOT NULL,
    Description NVARCHAR(500) NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NULL
);
CREATE UNIQUE INDEX UX_SystemSettings_Key ON dbo.SystemSettings([Key]);
