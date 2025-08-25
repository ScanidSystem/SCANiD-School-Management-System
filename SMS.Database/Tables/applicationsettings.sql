CREATE TABLE [dbo].[applicationsettings]
(
	[id] INT NOT NULL IDENTITY, 
	[grwithprefix] bit not null,
    CONSTRAINT [PK_applicationsettings] PRIMARY KEY ([id])
)
