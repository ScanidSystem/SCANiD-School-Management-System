CREATE TABLE [dbo].[marksheetperformanace]
(
	[id] INT NOT NULL IDENTITY, 
	[Rollno] [nvarchar](500) NULL,
	[Grno] [nvarchar](500) NULL,
	[Studentname] [nvarchar](500) NULL,
	[Std] [nvarchar](500) NULL,
	[Div] [nvarchar](500) NULL,
	[Subjectname] [nvarchar](500) NULL,
	[Total] [nvarchar](50) NULL,
	[finaltotal] [nvarchar](50) NULL,
	[percentage] [nvarchar](50) NULL,
	[Grade] [nvarchar](50) NULL,
	[academicyear] [nvarchar](300) NULL,
	[percent_grade] [nvarchar](50) NULL
    CONSTRAINT [PK_marksheetperformanace] PRIMARY KEY ([Id]) 
)
