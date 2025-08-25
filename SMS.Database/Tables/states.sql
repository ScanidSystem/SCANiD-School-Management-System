CREATE TABLE [dbo].[states]
(
	[id] INT NOT NULL IDENTITY, 
	[state] VARCHAR(100),
	[description] VARCHAR(100),
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50),
    CONSTRAINT [PK_states] PRIMARY KEY ([Id]) 
)

