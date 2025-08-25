CREATE TABLE [dbo].[fourthchildmaster]
(
	[id] INT NOT NULL IDENTITY, 
	[std] VARCHAR(100) NOT NULL, 
	[feeparticular] VARCHAR(100) NOT NULL,
	[academicyear] VARCHAR(100) NOT NULL,
	[isactive] BIT NOT NULL,
	[createdon] datetime,
	[createdby] VARCHAR(50),
	[lastupdatedon] datetime,
	[lastupdatedby] VARCHAR(50),
    CONSTRAINT [PK_fourthchildmaster] PRIMARY KEY ([id]) 
)


