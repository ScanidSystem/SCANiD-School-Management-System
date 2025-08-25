CREATE TABLE [dbo].[schooludidetails]
(
	[id] INT NOT NULL IDENTITY, 
	[std] INT,
	[schoolname] NVARCHAR(500),
	[schooludise] NVARCHAR(200),
	[academicyear] NVARCHAR(100),
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50), 
    CONSTRAINT [PK_schooludidetails] PRIMARY KEY ([Id]) 
)
