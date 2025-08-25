CREATE TABLE [dbo].[grades]
(
	[id] INT NOT NULL IDENTITY, 
	[grade] NVARCHAR(200),
	[description] NVARCHAR(200),
	[academicyear] NVARCHAR(100),
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50), 
    CONSTRAINT [PK_grades] PRIMARY KEY ([Id]) 
)
