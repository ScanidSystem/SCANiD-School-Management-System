
ALTER TABLE StdPromotion ADD ID int identity(1,1) not null
GO

ALTER TABLE StdPromotion
add CONSTRAINT pk_StdPromotion primary key(ID)
GO


ALTER TABLE StdPromotion ADD isactive bit
GO

ALTER TABLE StdPromotion ADD createdon datetime 
GO

ALTER TABLE StdPromotion ADD createdby varchar(50)
GO

ALTER TABLE StdPromotion ADD lastupdatedon datetime 
GO

ALTER TABLE StdPromotion ADD lastupdatedby varchar(50)
GO

UPDATE StdPromotion set isactive = 1
GO