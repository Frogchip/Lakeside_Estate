CREATE TABLE [dbo].[CardInfo] (
    [PayID]           INT           NOT NULL,
    [Cardholder Name] NVARCHAR (50) NOT NULL,
    [Card Number]     NVARCHAR (50) NOT NULL,
    [Expiry Date]     NVARCHAR (50) NOT NULL,
    [CVV]             NVARCHAR (50) NOT NULL,
    PRIMARY KEY CLUSTERED ([PayID] ASC)
);

