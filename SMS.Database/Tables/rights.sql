CREATE TABLE [dbo].[rights]
(
	[id] INT NOT NULL IDENTITY, 
	[right] VARCHAR(50),
	[description] VARCHAR(100), 
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50), 
    CONSTRAINT [PK_rights] PRIMARY KEY ([id]),
)
