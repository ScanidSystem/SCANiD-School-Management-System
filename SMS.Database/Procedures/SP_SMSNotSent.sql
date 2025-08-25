SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

ALTER Procedure [dbo].[SP_SMSNotSent]
@shiftname nvarchar(50),
@std nvarchar(10),
@div nvarchar(10),
@fromdate nvarchar(11),
@todate nvarchar(11),
@studname nvarchar(50),
@punchtype int
AS
BEGIN
Create Table #tempnosms
(
	[cardid] nvarchar(30),
	[std] nvarchar(11),
	[div] nvarchar(11),
	[rollno] nvarchar(50),
	[fullname] nvarchar(100),
	[shiftname] nvarchar(50),
	[schoolname] nvarchar(500),
	[address] nvarchar(500),
	[logopath] nvarchar(50),
	[date] nvarchar(11),
	[intime] nvarchar(6),
	[mobile] nvarchar(20)
)

IF @punchtype=1
Begin
IF @shiftname='ALL' And @std='ALL' AND @div='ALL' AND @studname='ALL'
BEGIN
Insert into #tempnosms Select stm.[Cardid],stm.[std],stm.[div],stm.[rollno],stm.[fullname],stm.[shiftname],sm.[schoolname],sm.[address],sm.[logopath],@fromdate,stm.[intime],stm.[MOBILE]
From View_stud_attendEntry as stm ,Schoolmaster as sm
where stm.CardID NOT IN(Select CARDID From sms_log where smsdate=@fromdate and punchtype=1 and smsstatus=1) and stm.SpanIntime<=stm.InTime And stm.graceintime>stm.InTime and stm.Date1=@fromdate;
END
ELSE IF @std='ALL' AND @div='ALL' AND @studname='ALL'
BEGIN
Insert into #tempnosms Select stm.[Cardid],stm.[std],stm.[div],stm.[rollno],stm.[fullname],stm.[shiftname],sm.[schoolname],sm.[address],sm.[logopath],@fromdate,stm.[intime],stm.[MOBILE]
From View_stud_attendEntry as stm ,Schoolmaster as sm
where stm.CardID NOT IN(Select CARDID From sms_log where smsdate=@fromdate and punchtype=1 and smsstatus=1) and stm.SHIFTNAME=@shiftname and stm.SpanIntime<=stm.InTime And stm.graceintime>stm.InTime and stm.Date1=@fromdate;
END
ELSE IF @div='ALL' AND @studname='ALL'
BEGIN
Insert into #tempnosms Select stm.[Cardid],stm.[std],stm.[div],stm.[rollno],stm.[fullname],stm.[shiftname],sm.[schoolname],sm.[address],sm.[logopath],@fromdate,stm.[intime],stm.[MOBILE]
From View_stud_attendEntry as stm ,Schoolmaster as sm
where stm.CardID NOT IN(Select CARDID From sms_log where smsdate=@fromdate and punchtype=1 and smsstatus=1) and stm.SHIFTNAME=@shiftname and stm.std=@std and stm.SpanIntime<=stm.InTime And stm.graceintime>stm.InTime and stm.Date1=@fromdate;
END
ELSE IF @studname='ALL'
BEGIN
Insert into #tempnosms Select stm.[Cardid],stm.[std],stm.[div],stm.[rollno],stm.[fullname],stm.[shiftname],sm.[schoolname],sm.[address],sm.[logopath],@fromdate,stm.[intime],stm.[MOBILE]
From View_stud_attendEntry as stm ,Schoolmaster as sm
where stm.CardID NOT IN(Select CARDID From sms_log where smsdate=@fromdate and punchtype=1 and smsstatus=1) and stm.SHIFTNAME=@shiftname and stm.std=@std and stm.div=@div and stm.SpanIntime<=stm.InTime And stm.graceintime>stm.InTime and stm.Date1=@fromdate;
END
ELSE 
BEGIN
Insert into #tempnosms Select stm.[Cardid],stm.[std],stm.[div],stm.[rollno],stm.[fullname],stm.[shiftname],sm.[schoolname],sm.[address],sm.[logopath],@fromdate,stm.[intime],stm.[MOBILE]
From View_stud_attendEntry as stm ,Schoolmaster as sm
where stm.CardID NOT IN(Select CARDID From sms_log where smsdate=@fromdate and punchtype=1 and smsstatus=1) and stm.SHIFTNAME=@shiftname and stm.std=@std and stm.div=@div and stm.SpanIntime<=stm.InTime And stm.graceintime>stm.InTime and stm.Date1=@fromdate and stm.fullname=@studname;
END
END
ELSE IF @punchtype=2
Begin
IF @shiftname='ALL' And @std='ALL' AND @div='ALL' AND @studname='ALL'
BEGIN
Insert into #tempnosms Select stm.[Cardid],stm.[std],stm.[div],stm.[rollno],stm.[fullname],stm.[shiftname],sm.[schoolname],sm.[address],sm.[logopath],@fromdate,stm.[intime],stm.[MOBILE]
From View_stud_attendEntry as stm ,Schoolmaster as sm
where stm.CardID NOT IN(Select CARDID From sms_log where smsdate=@fromdate and punchtype=2 and smsstatus=1) and stm.InTime>=stm.EndTime and stm.Date1=@fromdate;
END
ELSE IF @std='ALL' AND @div='ALL' AND @studname='ALL'
BEGIN
Insert into #tempnosms Select stm.[Cardid],stm.[std],stm.[div],stm.[rollno],stm.[fullname],stm.[shiftname],sm.[schoolname],sm.[address],sm.[logopath],@fromdate,stm.[intime],stm.[MOBILE]
From View_stud_attendEntry as stm ,Schoolmaster as sm
where stm.CardID NOT IN(Select CARDID From sms_log where smsdate=@fromdate and punchtype=2 and smsstatus=1) and stm.SHIFTNAME=@shiftname and stm.InTime>=stm.EndTime and stm.Date1=@fromdate;
END
ELSE IF @div='ALL' AND @studname='ALL'
BEGIN
Insert into #tempnosms Select stm.[Cardid],stm.[std],stm.[div],stm.[rollno],stm.[fullname],stm.[shiftname],sm.[schoolname],sm.[address],sm.[logopath],@fromdate,stm.[intime],stm.[MOBILE]
From View_stud_attendEntry as stm ,Schoolmaster as sm
where stm.CardID NOT IN(Select CARDID From sms_log where smsdate=@fromdate and punchtype=2 and smsstatus=1) and stm.SHIFTNAME=@shiftname and stm.std=@std and stm.InTime>=stm.EndTime and stm.Date1=@fromdate;
END
ELSE IF @studname='ALL'
BEGIN
Insert into #tempnosms Select stm.[Cardid],stm.[std],stm.[div],stm.[rollno],stm.[fullname],stm.[shiftname],sm.[schoolname],sm.[address],sm.[logopath],@fromdate,stm.[intime],stm.[MOBILE]
From View_stud_attendEntry as stm ,Schoolmaster as sm
where stm.CardID NOT IN(Select CARDID From sms_log where smsdate=@fromdate and punchtype=2 and smsstatus=1) and stm.SHIFTNAME=@shiftname and stm.std=@std and stm.div=@div and stm.InTime>=stm.EndTime and stm.Date1=@fromdate;
END
ELSE 
BEGIN
Insert into #tempnosms Select stm.[Cardid],stm.[std],stm.[div],stm.[rollno],stm.[fullname],stm.[shiftname],sm.[schoolname],sm.[address],sm.[logopath],@fromdate,stm.[intime],stm.[MOBILE]
From View_stud_attendEntry as stm ,Schoolmaster as sm
where stm.CardID NOT IN(Select CARDID From sms_log where smsdate=@fromdate and punchtype=2 and smsstatus=1) and stm.SHIFTNAME=@shiftname and stm.std=@std and stm.div=@div and stm.InTime>=stm.EndTime and stm.Date1=@fromdate and stm.fullname=@studname;
END
END
Select * from #tempnosms;
END

GO


