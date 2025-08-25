
ALTER TABLE BusGroupMaster ADD id int identity(1,1) not null
GO

ALTER TABLE BusGroupMaster
add CONSTRAINT pk_BusGroupMaster_ID primary key(ID)
GO

ALTER TABLE BusGroupMaster ADD description VARCHAR(100) 
GO

ALTER TABLE BusGroupMaster ADD isactive bit 
GO

ALTER TABLE BusGroupMaster ADD createdon datetime 
GO

ALTER TABLE BusGroupMaster ADD createdby varchar(50)
GO

ALTER TABLE BusGroupMaster ADD lastupdatedon datetime 
GO

ALTER TABLE BusGroupMaster ADD lastupdatedby varchar(50)
GO

UPDATE BusGroupMaster set isactive = 1
