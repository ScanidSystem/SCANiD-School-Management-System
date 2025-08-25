
ALTER TABLE Academicyear
DROP CONSTRAINT  PK__Academic__809A238A6477C686;

ALTER TABLE Academicyear ADD ID int identity(1,1) not null
GO

ALTER TABLE Academicyear
add CONSTRAINT pk_Academicyear_ID primary key(ID)
GO

ALTER TABLE Academicyear DROP COLUMN status
GO

ALTER TABLE Academicyear ADD description VARCHAR(100) 
GO

ALTER TABLE Academicyear ADD isactive bit 
GO

ALTER TABLE Academicyear ADD createdon datetime 
GO

ALTER TABLE Academicyear ADD createdby varchar(50)
GO

ALTER TABLE Academicyear ADD lastupdatedon datetime 
GO

ALTER TABLE Academicyear ADD lastupdatedby varchar(50)
GO

UPDATE Academicyear set isactive = 1
GO