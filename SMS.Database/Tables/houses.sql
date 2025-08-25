
CREATE TABLE [dbo].[houses]
(
	[id] INT NOT NULL IDENTITY, 
	[house] VARCHAR(100),
	[description] VARCHAR(100),
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50), 
    CONSTRAINT [PK_houses] PRIMARY KEY ([id]), 
)
