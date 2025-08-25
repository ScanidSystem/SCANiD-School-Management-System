ALTER TABLE Caste
DROP CONSTRAINT  PK__Caste__6B6F60EE726DB245;

ALTER TABLE Caste ADD ID int identity(1,1) not null
GO
ALTER TABLE Caste
add CONSTRAINT pk_Caste primary key(ID)
GO

ALTER TABLE Caste ADD description varchar(100)
GO

ALTER TABLE Caste ADD isactive bit
GO

ALTER TABLE Caste ADD createdon datetime 
GO

ALTER TABLE Caste ADD createdby varchar(50)
GO

ALTER TABLE Caste ADD lastupdatedon datetime 
GO

ALTER TABLE Caste ADD lastupdatedby varchar(50)
GO


UPDATE Caste set isactive = 1
GO