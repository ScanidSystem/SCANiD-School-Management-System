CREATE TABLE [dbo].[subjectteachersdetails]
(
	[id] INT NOT NULL IDENTITY, 
	[teachername] [nvarchar](500) NULL,
	[subjectname] [nvarchar](500) NULL,
	[std] [nvarchar](500) NULL,
	[div] [nvarchar](500) NULL,
	[academicyear] NVARCHAR(100),
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50),
    CONSTRAINT [PK_subjectteachersdetails] PRIMARY KEY ([id]) 
)
