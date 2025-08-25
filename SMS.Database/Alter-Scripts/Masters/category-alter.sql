ALTER TABLE Category
DROP CONSTRAINT  PK__Category__F7F53CC3A95E10DA;

ALTER TABLE Category ADD ID int identity(1,1) not null
GO
ALTER TABLE Category
add CONSTRAINT pk_Category primary key(ID)
GO

ALTER TABLE Category ADD description varchar(100)
GO

ALTER TABLE Category ADD isactive bit
GO

ALTER TABLE Category ADD createdon datetime 
GO

ALTER TABLE Category ADD createdby varchar(50)
GO

ALTER TABLE Category ADD lastupdatedon datetime 
GO

ALTER TABLE Category ADD lastupdatedby varchar(50)
GO


UPDATE Category set isactive = 1
GO