CREATE TABLE [dbo].[PodBooking] (
    [BookingID]    INT           IDENTITY (1, 1) NOT NULL,
    [CustForename] NVARCHAR (50) NOT NULL,
    [CustSurname]  NVARCHAR (50) NOT NULL,
    [PodType]      NVARCHAR (50) NOT NULL,
    [PodNum]       NVARCHAR (50) NOT NULL,
    [Course]       NVARCHAR (50) NOT NULL,
    [Provisional]  NVARCHAR (50) NULL,
    [LengthOfStay] NVARCHAR (50) NOT NULL,
    [StartDate]    NVARCHAR (50) NOT NULL,
    [EndingDate]   NVARCHAR (50) NOT NULL,
    [CustomerID] INT NOT NULL, 
    [PodsID] INT NOT NULL, 
    PRIMARY KEY CLUSTERED ([BookingID] ASC), 
    CONSTRAINT [CustFK] FOREIGN KEY ([CustomerID]) REFERENCES [dbo].[Customer] ([CustID]), 
    CONSTRAINT [PodFK] FOREIGN KEY ([PodsID]) REFERENCES [dbo].[Pods] ([PodID]),
);

