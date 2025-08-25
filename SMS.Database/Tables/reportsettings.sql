CREATE TABLE [dbo].[reportsettings]
(
	[Id] INT NOT NULL IDENTITY, 
	[report] VARCHAR(200),
	[reporttype] VARCHAR(200),
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50), 
    CONSTRAINT [PK_reportsettings] PRIMARY KEY ([Id]) 
)
