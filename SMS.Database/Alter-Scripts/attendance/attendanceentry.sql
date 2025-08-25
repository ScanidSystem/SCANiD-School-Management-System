
ALTER TABLE AttendanceEntry
DROP CONSTRAINT  PK_Id;

ALTER TABLE AttendanceEntry ADD id int identity(1,1) not null
GO

ALTER TABLE AttendanceEntry
add CONSTRAINT pk_AttendanceEntry_id primary key(ID)
GO

ALTER TABLE AttendanceEntry ADD outtime NVARCHAR(200) 
GO

ALTER TABLE AttendanceEntry ADD studentid INT 
GO

ALTER TABLE AttendanceEntry ADD staffid INT 
GO

ALTER TABLE AttendanceEntry ADD ismanualattendance bit 
GO

ALTER TABLE AttendanceEntry ADD createdon datetime 
GO

ALTER TABLE AttendanceEntry ADD createdby varchar(50)
GO
