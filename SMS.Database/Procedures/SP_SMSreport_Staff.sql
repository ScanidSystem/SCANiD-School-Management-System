CREATE Procedure [dbo].[SP_SMSreport_Staff]
@fromdate nvarchar(12),
@todate nvarchar(12),
@shiftname nvarchar(50),
@staffname nvarchar(100),
@smstype int
AS
BEGIN
IF @shiftname='ALL'  AND @staffname='ALL'
Begin
select Fname as studentname,Empcode,Designation,gender,shiftname,cardid,smsdate as [Date],smstime,smstext as [message],punchtype,smscontact as contact,punchtime,smsstatus,schoolname,[address],logopath 
from View_Staff_SMSLog
Where [punchtype]=@smstype and [smsdate] Between @fromdate And @todate And smsstatus=1;
END
ELSE IF @staffname='ALL'
BEGIN
select Fname as studentname,Empcode,Designation,gender,shiftname,cardid,smsdate as [Date],smstime,smstext as [message],punchtype,smscontact as contact,punchtime,smsstatus,schoolname,[address],logopath
from View_Staff_SMSLog
Where [punchtype]=@smstype and [smsdate] Between @fromdate And @todate And [shiftname]=@shiftname And smsstatus=1;
END
ELSE
BEGIN
select Fname as studentname,Empcode,Designation,gender,shiftname,cardid,smsdate as [Date],smstime,smstext as [message],punchtype,smscontact as contact,punchtime,smsstatus,schoolname,[address],logopath
from View_Staff_SMSLog
Where [punchtype]=@smstype and [smsdate] Between @fromdate And @todate And [shiftname]=@shiftname and [Fname]=@staffname And smsstatus=1;
END
END

GO

