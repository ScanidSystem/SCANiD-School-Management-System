
ALTER TABLE FineCategory ADD id int identity(1,1) not null
GO

ALTER TABLE FineCategory
add CONSTRAINT pk_FineCategory_id primary key(id)
GO

ALTER TABLE FineCategory ADD isactive bit 
GO

ALTER TABLE FineCategory ADD createdon datetime 
GO

ALTER TABLE FineCategory ADD createdby varchar(50)
GO

ALTER TABLE FineCategory ADD lastupdatedon datetime 
GO

ALTER TABLE FineCategory ADD lastupdatedby varchar(50)
GO

UPDATE FineCategory set isactive = 1
GO