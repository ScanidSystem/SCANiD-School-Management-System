
ALTER TABLE FreeshipRules ADD ID int identity(1,1) not null
GO

ALTER TABLE FreeshipRules
add CONSTRAINT pk_FreeshipRules_ID primary key(ID)
GO

ALTER TABLE FreeshipRules ADD isactive bit 
GO

ALTER TABLE FreeshipRules ADD createdon datetime 
GO

ALTER TABLE FreeshipRules ADD createdby varchar(50)
GO

ALTER TABLE FreeshipRules ADD lastupdatedon datetime 
GO

ALTER TABLE FreeshipRules ADD lastupdatedby varchar(50)
GO

UPDATE FreeshipRules set isactive = 1
GO