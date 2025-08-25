ALTER TABLE BloodGroup
DROP CONSTRAINT  PK__BloodGro__2611B059418C1331;

ALTER TABLE BloodGroup ADD ID int identity(1,1) not null
GO

ALTER TABLE BloodGroup
add CONSTRAINT pk_BloodGroup primary key(ID)
GO

ALTER TABLE BloodGroup ADD description varchar(100)
GO

ALTER TABLE BloodGroup ADD isactive bit
GO

ALTER TABLE BloodGroup ADD createdon datetime 
GO

ALTER TABLE BloodGroup ADD createdby varchar(50)
GO

ALTER TABLE BloodGroup ADD lastupdatedon datetime 
GO

ALTER TABLE BloodGroup ADD lastupdatedby varchar(50)
GO

UPDATE BloodGroup set isactive = 1
GO