ALTER TABLE SubCaste
DROP CONSTRAINT  PK__SubCaste__CA8DA2BDC29DB51F;

ALTER TABLE SubCaste ADD ID int identity(1,1) not null
GO
ALTER TABLE SubCaste
add CONSTRAINT pk_SubCaste primary key(ID)
GO

ALTER TABLE SubCaste ADD description varchar(100)
GO

ALTER TABLE SubCaste ADD isactive bit
GO

ALTER TABLE SubCaste ADD createdon datetime 
GO

ALTER TABLE SubCaste ADD createdby varchar(50)
GO

ALTER TABLE SubCaste ADD lastupdatedon datetime 
GO

ALTER TABLE SubCaste ADD lastupdatedby varchar(50)
GO

UPDATE SubCaste set isactive = 1
GO