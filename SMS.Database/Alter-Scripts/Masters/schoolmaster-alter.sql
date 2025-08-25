ALTER TABLE SchoolMaster
DROP CONSTRAINT  PK__SchoolMa__E3D5B6A430C153BE;

ALTER TABLE SchoolMaster ADD ID int identity(1,1) not null
GO
ALTER TABLE SchoolMaster
add CONSTRAINT pk_SchoolMaster primary key(ID)
GO

ALTER TABLE SchoolMaster ALTER COLUMN presentsms BIT
GO

ALTER TABLE SchoolMaster ALTER COLUMN autobirthsms BIT
GO

ALTER TABLE SchoolMaster ADD enableemail BIT
GO

ALTER TABLE SchoolMaster ADD principalsignpath varchar(200)
GO

ALTER TABLE SchoolMaster ADD cardbackground varchar(200)
GO

ALTER TABLE SchoolMaster ADD mobile varchar(15)
GO

ALTER TABLE SchoolMaster ADD enablewhatsapp BIT 
GO

ALTER TABLE SchoolMaster ADD createdon datetime 
GO

ALTER TABLE SchoolMaster ADD createdby varchar(50)
GO

ALTER TABLE SchoolMaster ADD lastupdatedon datetime 
GO

ALTER TABLE SchoolMaster ADD lastupdatedby varchar(50)
GO
