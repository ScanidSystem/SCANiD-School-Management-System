
ALTER TABLE div ADD ID int identity(1,1) not null
GO
ALTER TABLE div
add CONSTRAINT pk_div_ID primary key(ID)
GO


ALTER TABLE div ADD description varchar(100) 
GO

ALTER TABLE div ADD isactive bit
GO

ALTER TABLE div ADD createdon datetime 
GO

ALTER TABLE div ADD createdby varchar(50)
GO

ALTER TABLE div ADD lastupdatedon datetime 
GO

ALTER TABLE div ADD lastupdatedby varchar(50)
GO


UPDATE div set isactive = 1
GO