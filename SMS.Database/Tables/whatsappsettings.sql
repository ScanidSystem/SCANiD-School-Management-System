CREATE TABLE [dbo].[whatsappsettings]
(
	[id] [int] IDENTITY(1,1) NOT NULL,
	[provider] [nvarchar](500) NULL,
	[url] [nvarchar](max) NULL,
	[username] [nvarchar](500) NULL,
	[password] [nvarchar](500) NULL,
	[defaultsender] BIT,
	[authrization] [nvarchar](200) NULL,
	[namespacecode] [nvarchar](200) NULL,
	[isactive] [bit] NULL,
	[createdon] [datetime] NULL,
	[createdby] [varchar](50) NULL,
	[lastupdatedon] [datetime] NULL,
	[lastupdatedby] [varchar](50) NULL, 
    CONSTRAINT [PK_whatsappsettings] PRIMARY KEY ([id]),
)
