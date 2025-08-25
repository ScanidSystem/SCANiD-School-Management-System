ALTER TABLE LeavingCertificate ADD ID int identity(1,1) not null
GO

ALTER TABLE LeavingCertificate
add CONSTRAINT pk_LeavingCertificate_ID primary key(ID)
GO

ALTER TABLE LeavingCertificate ADD isactive bit 
GO

ALTER TABLE LeavingCertificate ADD createdon datetime 
GO

ALTER TABLE LeavingCertificate ADD createdby varchar(50)
GO

ALTER TABLE LeavingCertificate ADD lastupdatedon datetime 
GO

ALTER TABLE LeavingCertificate ADD lastupdatedby varchar(50)
GO