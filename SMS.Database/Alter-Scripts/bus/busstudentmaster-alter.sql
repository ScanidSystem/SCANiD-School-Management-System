

ALTER TABLE BusStudentMaster ADD id int identity(1,1) not null
GO

ALTER TABLE BusStudentMaster
add CONSTRAINT pk_BusStudentMaster_ID primary key(ID)
GO

ALTER TABLE BusStudentMaster ADD academicyear varchar(50)
GO

ALTER TABLE BusStudentMaster ADD isactive bit 
GO

ALTER TABLE BusStudentMaster ADD createdon datetime 
GO

ALTER TABLE BusStudentMaster ADD createdby varchar(50)
GO

ALTER TABLE BusStudentMaster ADD lastupdatedon datetime 
GO

ALTER TABLE BusStudentMaster ADD lastupdatedby varchar(50)
GO

UPDATE BusStudentMaster set isactive = 1
