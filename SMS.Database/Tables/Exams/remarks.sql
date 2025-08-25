CREATE TABLE [dbo].[remarks]
(
	[id] INT NOT NULL IDENTITY, 
	[student] INT,
	[std] INT,
	[div] INT,
	[exam] INT,
	[specialprogress] [nvarchar](500) NULL,
	[likingshobbies] [nvarchar](500) NULL,
	[needimprovments] [nvarchar](500) NULL,
	[academicyear] [nvarchar](100) NULL,
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50), 
    CONSTRAINT [PK_remarks] PRIMARY KEY ([id]), 
)
