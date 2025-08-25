CREATE TABLE [dbo].[admissiontypes]
(
	[id] INT NOT NULL IDENTITY, 
	[admissiontype] VARCHAR(100),
	[description] VARCHAR(100),
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50),
    CONSTRAINT [PK_admissiontypes] PRIMARY KEY ([id]) 
)
