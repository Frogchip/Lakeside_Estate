CREATE TABLE [dbo].[Staff] (
    [StaffID]  INT        IDENTITY (1, 1) NOT NULL,
    [Forename] NVARCHAR(50) NULL,
    [Surname]  NVARCHAR(50) NULL,
    PRIMARY KEY CLUSTERED ([StaffID] ASC)
);

