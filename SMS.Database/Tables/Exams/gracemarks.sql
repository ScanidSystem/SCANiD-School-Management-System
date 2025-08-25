CREATE TABLE [dbo].[gracemarks]
(
	[id] INT NOT NULL IDENTITY, 
	[student] INT,
	[std] INT,
	[div] INT,
	[subjectname] INT,
	[gracemrk] [nvarchar](50) NULL,
	[academicyear] [nvarchar](300) NULL,
	[examname] INT,
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50),
    CONSTRAINT [PK_gracemarks] PRIMARY KEY ([Id]) 
)
