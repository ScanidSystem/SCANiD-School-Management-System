
ALTER TABLE Designation ADD ID int identity(1,1) not null
GO

ALTER TABLE Designation
add CONSTRAINT pk_Designation_ID primary key(ID)
GO

ALTER TABLE Designation ADD description varchar(50) 
GO

ALTER TABLE Designation ADD isactive bit 
GO

ALTER TABLE Designation ADD createdon datetime 
GO

ALTER TABLE Designation ADD createdby varchar(50)
GO

ALTER TABLE Designation ADD lastupdatedon datetime 
GO

ALTER TABLE Designation ADD lastupdatedby varchar(50)
GO

UPDATE Designation set isactive = 1
