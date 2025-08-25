CREATE TABLE [dbo].[freshiptypes]
(
	[id] INT NOT NULL IDENTITY, 
	[freeshiptype] VARCHAR(100),
	[description] VARCHAR(100),
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50),
    CONSTRAINT [PK_freshiptypes] PRIMARY KEY ([Id]) 
)

