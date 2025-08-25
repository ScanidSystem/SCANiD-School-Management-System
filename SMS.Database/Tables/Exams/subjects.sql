CREATE TABLE [dbo].[subjects]
(
	[id] INT NOT NULL IDENTITY, 
	[subject] NVARCHAR(200),
	[description] NVARCHAR(200),
	[acamdeicyear] NVARCHAR(200),
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50), 
    CONSTRAINT [PK_subjects] PRIMARY KEY ([id]) 
)
