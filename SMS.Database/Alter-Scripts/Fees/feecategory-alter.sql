
ALTER TABLE feecategory ADD ID int identity(1,1) not null
GO

ALTER TABLE feecategory
add CONSTRAINT pk_feecategory_ID primary key(ID)
GO

ALTER TABLE feecategory ADD isactive bit 
GO

ALTER TABLE feecategory ADD createdon datetime 
GO

ALTER TABLE feecategory ADD createdby varchar(50)
GO

ALTER TABLE feecategory ADD lastupdatedon datetime 
GO

ALTER TABLE feecategory ADD lastupdatedby varchar(50)
GO

UPDATE feecategory set isactive = 1
GO