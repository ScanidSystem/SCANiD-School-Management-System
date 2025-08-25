CREATE TABLE [dbo].[role_rights]
(
	[id] INT NOT NULL IDENTITY, 
	[roleid] INT NOT NULL,
	[rightid] INT NOT NULL,
	[isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50), 
    CONSTRAINT [PK_role_rights] PRIMARY KEY ([id]) 
)
