
ALTER TABLE staffmaster
DROP CONSTRAINT  staffmastpk;

ALTER TABLE staffmaster ADD ID int identity(1,1) not null
GO

ALTER TABLE staffmaster
add CONSTRAINT pk_staffmaster_ID primary key(ID)
GO

ALTER TABLE staffmaster ADD password VARCHAR(500) 
GO

ALTER TABLE staffmaster ADD passwordsalt VARCHAR(500) 
GO

ALTER TABLE staffmaster ADD roleid INT 
GO

ALTER TABLE staffmaster ADD webphotopath VARCHAR(500) 
GO

ALTER TABLE staffmaster ADD dateofjoining VARCHAR(20) 
GO

ALTER TABLE staffmaster ADD dateofretirement VARCHAR(20) 
GO

ALTER TABLE staffmaster ADD isactive bit 
GO

ALTER TABLE staffmaster ADD createdon datetime 
GO

ALTER TABLE staffmaster ADD createdby varchar(50)
GO

ALTER TABLE staffmaster ADD lastupdatedon datetime 
GO

ALTER TABLE staffmaster ADD lastupdatedby varchar(50)
GO

UPDATE staffmaster set isactive = 1
GO