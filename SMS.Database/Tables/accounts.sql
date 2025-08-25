CREATE TABLE [dbo].[accounts]
(
	[id] INT NOT NULL IDENTITY, 
	[account] VARCHAR(100),
	[description] VARCHAR(100),
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50), 
    CONSTRAINT [PK_accounts] PRIMARY KEY ([id]),
)
