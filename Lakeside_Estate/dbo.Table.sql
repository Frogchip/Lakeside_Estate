CREATE TABLE [dbo].Customer
(
	[CustID] INT NOT NULL PRIMARY KEY, 
    [Forename] NVARCHAR(50) NOT NULL, 
    [Surname] NVARCHAR(50) NOT NULL, 
    [DOB] DATE NOT NULL, 
    [Address1] NVARCHAR(50) NOT NULL, 
    [Address2] NVARCHAR(50) NOT NULL, 
    [Address3] NVARCHAR(50) NOT NULL, 
    [Postcode] NVARCHAR(50) NOT NULL, 
    [Email] NVARCHAR(50) NOT NULL
)
