CREATE TABLE [dbo].[standardgrades]
(
	[id] INT NOT NULL IDENTITY,
	[minmarks] INT,
	[maxmarks] INT,
	[standard] INT,
	[grade] INT,
	[academicyear] NVARCHAR(100),
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50), 
    CONSTRAINT [PK_standardgrades] PRIMARY KEY ([Id]) 
)
