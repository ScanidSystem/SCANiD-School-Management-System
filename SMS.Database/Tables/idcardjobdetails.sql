CREATE TABLE [dbo].[idcardjobdetails]
(
	[id] INT NOT NULL IDENTITY, 
	[studentid] INT NOT NULL,
	[jobname] VARCHAR(200) NOT NULL,
	[jobtype] VARCHAR(200) NOT NULL,
	[comment] VARCHAR(500) NOT NULL,
	[academicyear] VARCHAR(200) NOT NULL,
	[createdon] DATETIME NOT NULL,
	[createdby] VARCHAR(200) NOT NULL,
    CONSTRAINT [PK_idcardjobdetails] PRIMARY KEY ([Id]) 
)
