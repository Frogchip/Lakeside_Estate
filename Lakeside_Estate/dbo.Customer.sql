CREATE TABLE [dbo].[Customer] (
    [CustID]   INT           NOT NULL,
    [Forename] NVARCHAR (50) NOT NULL,
    [Surname]  NVARCHAR (50) NOT NULL,
    [DOB]      NVARCHAR(50)          NOT NULL,
    [Address1] NVARCHAR (50) NOT NULL,
    [Address2] NVARCHAR (50) NULL,
    [Address3] NVARCHAR (50) NULL,
    [Postcode] NVARCHAR (50) NOT NULL,
    [Email]    NVARCHAR (50) NOT NULL,
    [PhoneNo]  NVARCHAR (50) NOT NULL,
    PRIMARY KEY CLUSTERED ([CustID] ASC)
);

