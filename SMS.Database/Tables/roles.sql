CREATE TABLE [dbo].[roles]
(
	[id] INT NOT NULL IDENTITY, 
	[role] VARCHAR(50),
	[description] VARCHAR(100),
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50), 
    CONSTRAINT [PK_roles] PRIMARY KEY ([id]) 
)
