CREATE TABLE [dbo].[errorlogs]
(
	[id] INT NOT NULL IDENTITY, 
	[action] VARCHAR(100),
	[controller] VARCHAR(100),
	[query] VARCHAR(300),
	[message] VARCHAR(500),
	[errordetails] VARCHAR(MAX),
	[username] VARCHAR(100),
	[createdon] DateTime,
    CONSTRAINT [PK_errorlogs] PRIMARY KEY ([id]) 
)
