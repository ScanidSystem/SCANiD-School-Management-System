CREATE TABLE [dbo].[idcardsettings]
(
	[id] INT NOT NULL IDENTITY, 
	[std] VARCHAR(100),
	[backgroundimage] VARCHAR(500),
	[orientation] VARCHAR(100),
	[font] VARCHAR(100),
	[fontsize] INT,
	[color] VARCHAR(100),
	[schoolid] INT NOT NULL,
	[isactive] BIT,
	[createdby] VARCHAR(100) NOT NULL,
	[createdon] DATETIME NOT NULL,
	[lastupdateby] VARCHAR(100) NOT NULL,
	[lastupdatedon] DATETIME NOT NULL,
    CONSTRAINT [PK_idcardsettings] PRIMARY KEY ([id]) 
)
