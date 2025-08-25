CREATE TABLE [dbo].[marksheetpromotion]
(
	[id] INT NOT NULL IDENTITY, 
	[student] INT,
	[std] INT,
	[div] INT,
	[exam] INT,
	[promotedstd] INT,
	[promoteddiv] INT,
	[academicyear] [nvarchar](100) NULL,
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50), 
    CONSTRAINT [PK_promotion] PRIMARY KEY ([Id]) 
)
