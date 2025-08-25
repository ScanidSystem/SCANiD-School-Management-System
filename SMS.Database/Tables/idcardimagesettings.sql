CREATE TABLE [dbo].[idcardimagesettings]
(
	[id] INT NOT NULL IDENTITY, 
	[prefix] VARCHAR(100) NOT NULL,
	[imageextension] VARCHAR(100) NOT NULL,
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50),
    CONSTRAINT [PK_idcardimagesettings] PRIMARY KEY ([Id]) 
)
