CREATE TABLE [dbo].[EmailSettings]
(
	[id] INT NOT NULL IDENTITY, 
	[email] VARCHAR(200) NOT NULL,
	[password] VARCHAR(50) NOT NULL,
	[smtpserver] VARCHAR(200) NOT NULL,
	[port] VARCHAR(10) NOT NULL,
    [isactive] bit,
	[createdon] DATETIME,
	[createdby] VARCHAR(50),
	[lastupdatedon] DATETIME,
	[lastupdatedby] VARCHAR(50), 
	CONSTRAINT [PK_EmailSettings] PRIMARY KEY ([Id]) 
)
