ALTER TABLE StudentPromotion ADD ID int identity(1,1) not null
GO

ALTER TABLE StudentPromotion
add CONSTRAINT pk_StudentPromotion_ID primary key(ID)
GO


ALTER TABLE StudentPromotion ADD isactive bit 
GO

ALTER TABLE StudentPromotion ADD createdon datetime 
GO

ALTER TABLE StudentPromotion ADD createdby varchar(50)
GO

ALTER TABLE StudentPromotion ADD lastupdatedon datetime 
GO

ALTER TABLE StudentPromotion ADD lastupdatedby varchar(50)
GO

UPDATE StudentPromotion set isactive = 1
GO