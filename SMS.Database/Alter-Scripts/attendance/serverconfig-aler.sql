
ALTER TABLE ServerConfig ADD id int identity(1,1) not null
GO

ALTER TABLE ServerConfig
add CONSTRAINT pk_ServerConfig_id primary key(ID)
GO

ALTER TABLE ServerConfig ADD createdon datetime 
GO

ALTER TABLE ServerConfig ADD createdby varchar(50)
GO


ALTER TABLE ServerConfig ADD updatedon datetime 
GO

ALTER TABLE ServerConfig ADD updatedby varchar(50)
GO