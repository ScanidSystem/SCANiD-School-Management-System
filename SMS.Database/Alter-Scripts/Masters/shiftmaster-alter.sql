ALTER TABLE ShiftMaster
DROP CONSTRAINT  [PK__ShiftMas__EB2D15575A6A7B48];

ALTER TABLE ShiftMaster ADD ID int identity(1,1) not null
GO
ALTER TABLE ShiftMaster
add CONSTRAINT pk_ShiftMaster_ID primary key(ID)
GO


ALTER TABLE ShiftMaster ADD description varchar(100) 
GO

ALTER TABLE ShiftMaster ADD isactive bit
GO

ALTER TABLE ShiftMaster ADD createdon datetime 
GO

ALTER TABLE ShiftMaster ADD createdby varchar(50)
GO

ALTER TABLE ShiftMaster ADD lastupdatedon datetime 
GO

ALTER TABLE ShiftMaster ADD lastupdatedby varchar(50)
GO

UPDATE ShiftMaster set isactive = 1
GO