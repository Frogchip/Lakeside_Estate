CREATE TABLE [dbo].[Pods] (
    [PodID]      INT           IDENTITY (1, 1) NOT NULL,
    [PodNumber]  NVARCHAR (50) NOT NULL, 
    [PodType] NVARCHAR(50) NULL, 
    [Available] INT NULL, 
    CONSTRAINT [PK_Pods] PRIMARY KEY ([PodID]) 
);

