-- Run with Windows authentication:
-- sqlcmd -S localhost -E -b -i Database\CreateLibraryManagement.sql
-- Creates a NEW database; stops if that database already exists.
USE [master];
GO

IF DB_ID(N'LibraryManagement') IS NOT NULL
    THROW 50001, 'LibraryManagement already exists. No changes were made.', 1;

CREATE DATABASE [LibraryManagement];
GO

USE [LibraryManagement];
GO

-- Required by the filtered unique index, including for later data writes.
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

CREATE TABLE dbo.Readers
(
    ReaderId nvarchar(30) NOT NULL,
    ReaderName nvarchar(50) NOT NULL,
    ClassName nvarchar(50) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_Readers_IsActive DEFAULT (1),
    CONSTRAINT PK_Readers PRIMARY KEY (ReaderId),
    CONSTRAINT CK_Readers_Id CHECK (LEN(LTRIM(RTRIM(ReaderId))) > 0),
    CONSTRAINT CK_Readers_Name CHECK (LEN(LTRIM(RTRIM(ReaderName))) > 0)
);

-- One row per reader; either or both eye templates may be registered.
-- Store copied template bytes, never the SDK callback's memory address.
CREATE TABLE dbo.ReaderIris
(
    ReaderId nvarchar(30) NOT NULL,
    SdkUserId int NOT NULL,
    LeftIrisCode varbinary(max) NULL,
    RightIrisCode varbinary(max) NULL,
    RegisteredAt datetime2(0) NOT NULL
        CONSTRAINT DF_ReaderIris_RegisteredAt DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_ReaderIris PRIMARY KEY (ReaderId),
    CONSTRAINT UQ_ReaderIris_SdkUserId UNIQUE (SdkUserId),
    CONSTRAINT FK_ReaderIris_Readers FOREIGN KEY (ReaderId)
        REFERENCES dbo.Readers (ReaderId),
    CONSTRAINT CK_ReaderIris_SdkUserId CHECK (SdkUserId BETWEEN 1 AND 999999),
    CONSTRAINT CK_ReaderIris_HasTemplate CHECK
        (ISNULL(DATALENGTH(LeftIrisCode), 0) > 0
         OR ISNULL(DATALENGTH(RightIrisCode), 0) > 0),
    CONSTRAINT CK_ReaderIris_LeftTemplate CHECK
        (LeftIrisCode IS NULL OR DATALENGTH(LeftIrisCode) > 0),
    CONSTRAINT CK_ReaderIris_RightTemplate CHECK
        (RightIrisCode IS NULL OR DATALENGTH(RightIrisCode) > 0)
);

-- Each BookId identifies one physical copy. No IsActive field.
CREATE TABLE dbo.Books
(
    BookId nvarchar(30) NOT NULL,
    BookTitle nvarchar(200) NOT NULL,
    Author nvarchar(100) NULL,
    Publisher nvarchar(100) NULL,
    Location nvarchar(100) NULL,
    CONSTRAINT PK_Books PRIMARY KEY (BookId),
    CONSTRAINT CK_Books_Id CHECK (LEN(LTRIM(RTRIM(BookId))) > 0),
    CONSTRAINT CK_Books_Title CHECK (LEN(LTRIM(RTRIM(BookTitle))) > 0)
);

CREATE TABLE dbo.BorrowRecords
(
    BorrowId int IDENTITY(1,1) NOT NULL,
    ReaderId nvarchar(30) NOT NULL,
    BookId nvarchar(30) NOT NULL,
    BorrowTime datetime2(0) NOT NULL
        CONSTRAINT DF_BorrowRecords_BorrowTime DEFAULT (SYSDATETIME()),
    DueTime datetime2(0) NOT NULL,
    ReturnTime datetime2(0) NULL,
    RenewCount int NOT NULL CONSTRAINT DF_BorrowRecords_RenewCount DEFAULT (0),
    CONSTRAINT PK_BorrowRecords PRIMARY KEY (BorrowId),
    CONSTRAINT FK_BorrowRecords_Readers FOREIGN KEY (ReaderId)
        REFERENCES dbo.Readers (ReaderId),
    CONSTRAINT FK_BorrowRecords_Books FOREIGN KEY (BookId)
        REFERENCES dbo.Books (BookId),
    CONSTRAINT CK_BorrowRecords_DueTime CHECK (DueTime >= BorrowTime),
    CONSTRAINT CK_BorrowRecords_ReturnTime CHECK
        (ReturnTime IS NULL OR ReturnTime >= BorrowTime),
    CONSTRAINT CK_BorrowRecords_RenewCount CHECK (RenewCount >= 0)
);

-- Prevent the same physical copy being borrowed twice at the same time.
CREATE UNIQUE INDEX UX_BorrowRecords_UnreturnedBook
    ON dbo.BorrowRecords (BookId) WHERE ReturnTime IS NULL;
CREATE INDEX IX_BorrowRecords_ReaderTime
    ON dbo.BorrowRecords (ReaderId, BorrowTime);
CREATE INDEX IX_BorrowRecords_BorrowTime
    ON dbo.BorrowRecords (BorrowTime);

-- Plain-text password comparison, as requested. No initial account is seeded.
CREATE TABLE dbo.Administrators
(
    AdminId int IDENTITY(1,1) NOT NULL,
    UserName nvarchar(50) NOT NULL,
    [Password] nvarchar(100) COLLATE Latin1_General_100_BIN2 NOT NULL,
    CONSTRAINT PK_Administrators PRIMARY KEY (AdminId),
    CONSTRAINT UQ_Administrators_UserName UNIQUE (UserName),
    CONSTRAINT CK_Administrators_UserName CHECK
        (LEN(LTRIM(RTRIM(UserName))) > 0),
    CONSTRAINT CK_Administrators_Password CHECK (DATALENGTH([Password]) > 0)
);

-- A single global settings row. Updates affect future actions only.
CREATE TABLE dbo.BorrowSettings
(
    SettingId int NOT NULL CONSTRAINT DF_BorrowSettings_SettingId DEFAULT (1),
    MaxBorrowCount int NOT NULL CONSTRAINT DF_BorrowSettings_MaxBorrowCount DEFAULT (5),
    BorrowDays int NOT NULL CONSTRAINT DF_BorrowSettings_BorrowDays DEFAULT (30),
    MaxRenewCount int NOT NULL CONSTRAINT DF_BorrowSettings_MaxRenewCount DEFAULT (1),
    RenewDays int NOT NULL CONSTRAINT DF_BorrowSettings_RenewDays DEFAULT (30),
    CONSTRAINT PK_BorrowSettings PRIMARY KEY (SettingId),
    CONSTRAINT CK_BorrowSettings_SingleRow CHECK (SettingId = 1),
    CONSTRAINT CK_BorrowSettings_MaxBorrowCount CHECK (MaxBorrowCount > 0),
    CONSTRAINT CK_BorrowSettings_BorrowDays CHECK (BorrowDays > 0),
    CONSTRAINT CK_BorrowSettings_MaxRenewCount CHECK (MaxRenewCount >= 0),
    CONSTRAINT CK_BorrowSettings_RenewDays CHECK (RenewDays > 0)
);

INSERT INTO dbo.BorrowSettings
    (SettingId, MaxBorrowCount, BorrowDays, MaxRenewCount, RenewDays)
VALUES (1, 5, 30, 1, 30);

COMMIT TRANSACTION;
GO
