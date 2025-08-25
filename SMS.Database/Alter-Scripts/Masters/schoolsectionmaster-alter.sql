
ALTER TABLE SchoolSectionMaster ADD ID int identity(1,1) not null
GO
ALTER TABLE SchoolSectionMaster
add CONSTRAINT pk_SchoolSectionMaster_ID primary key(ID)
GO

ALTER TABLE SchoolSectionMaster ADD description varchar(100) 
GO

ALTER TABLE SchoolSectionMaster ADD isactive bit
GO

ALTER TABLE SchoolSectionMaster ADD createdon datetime 
GO

ALTER TABLE SchoolSectionMaster ADD createdby varchar(50)
GO

ALTER TABLE SchoolSectionMaster ADD lastupdatedon datetime 
GO

ALTER TABLE SchoolSectionMaster ADD lastupdatedby varchar(50)
GO

UPDATE SchoolSectionMaster set isactive = 1
GO