ALTER TABLE Bonafide ADD ID int identity(1,1) not null
GO

ALTER TABLE Bonafide
add CONSTRAINT pk_Bonafide_ID primary key(ID)
GO

ALTER TABLE Bonafide ADD isactive bit 
GO

ALTER TABLE Bonafide ADD createdon datetime 
GO

ALTER TABLE Bonafide ADD createdby varchar(50)
GO

ALTER TABLE Bonafide ADD lastupdatedon datetime 
GO

ALTER TABLE Bonafide ADD lastupdatedby varchar(50)
GO