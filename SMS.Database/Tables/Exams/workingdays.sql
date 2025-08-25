CREATE TABLE [dbo].[workingdays]
(
	[id] INT NOT NULL IDENTITY, 
	[std] NVARCHAR(200),
	[month] NVARCHAR(200),
	[totaldays] NVARCHAR(200),
	[academicyear] NVARCHAR(100),
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50),
    CONSTRAINT [PK_workingdays] PRIMARY KEY ([Id]) 
)
