
CREATE Procedure [dbo].[SP_SMSreport1]
@fromdate nvarchar(12),
@todate nvarchar(12),
@shiftname nvarchar(50),
@std nvarchar(50),
@div nvarchar(50),
@studentname nvarchar(100),
@smstype int
AS
BEGIN
IF @shiftname='ALL' And @std='ALL' AND @div='ALL' AND @studentname='ALL'
Begin
Select logtable.[studentid] as [Studentname], logtable.[Std], logtable.[Div], logtable.[smscontact] as [Contact], logtable.[smsdate] as [Date], logtable.[smstime],
logtable.[smstext] as [Message], '' AS [schoolname], '' AS [Address], '' AS [logopath]
From sms_log logtable 
INNER Join studentmaster mastertable
on logtable.std = mastertable.STD and logtable.div = mastertable.DIV and logtable.cardid = mastertable.CARDID
Where [punchtype]=@smstype and [smsdate] Between @fromdate And @todate And smsstatus=1;
END
ELSE IF @std='ALL' AND @div='ALL' AND @studentname='ALL'
BEGIN
Select logtable.[studentid] as [Studentname], logtable.[Std], logtable.[Div], logtable.[smscontact] as [Contact], logtable.[smsdate] as [Date], logtable.[smstime],
logtable.[smstext] as [Message], '' AS [schoolname], '' AS [Address], '' AS [logopath]
From sms_log logtable 
INNER Join studentmaster mastertable
on logtable.std = mastertable.STD and logtable.div = mastertable.DIV and logtable.cardid = mastertable.CARDID
Where [punchtype]=@smstype and [smsdate] Between @fromdate And @todate And [shiftname]=@shiftname And smsstatus=1;
END
ELSE IF @div='ALL' AND @studentname='ALL'
BEGIN
Select logtable.[studentid] as [Studentname], logtable.[Std], logtable.[Div], logtable.[smscontact] as [Contact], logtable.[smsdate] as [Date], logtable.[smstime],
logtable.[smstext] as [Message], '' AS [schoolname], '' AS [Address], '' AS [logopath]
From sms_log logtable 
INNER Join studentmaster mastertable
on logtable.std = mastertable.STD and logtable.div = mastertable.DIV and logtable.cardid = mastertable.CARDID
Where [punchtype]=@smstype and [smsdate] Between @fromdate And @todate And [shiftname]=@shiftname And logtable.[std]=@std And smsstatus=1;
END
ELSE IF @studentname='ALL'
BEGIN
Select logtable.[studentid] as [Studentname], logtable.[Std], logtable.[Div], logtable.[smscontact] as [Contact], logtable.[smsdate] as [Date], logtable.[smstime],
logtable.[smstext] as [Message], '' AS [schoolname], '' AS [Address], '' AS [logopath]
From sms_log logtable 
INNER Join studentmaster mastertable
on logtable.std = mastertable.STD and logtable.div = mastertable.DIV and logtable.cardid = mastertable.CARDID
Where [punchtype]=@smstype and [smsdate] Between @fromdate And @todate And [shiftname]=@shiftname And logtable.[std]=@std And logtable.[div]=@div And smsstatus=1;
END
ELSE
BEGIN
Select logtable.[studentid] as [Studentname], logtable.[Std], logtable.[Div], logtable.[smscontact] as [Contact], logtable.[smsdate] as [Date], logtable.[smstime],
logtable.[smstext] as [Message], '' AS [schoolname], '' AS [Address], '' AS [logopath]
From sms_log logtable 
INNER Join studentmaster mastertable
on logtable.std = mastertable.STD and logtable.div = mastertable.DIV and logtable.cardid = mastertable.CARDID
Where [punchtype]=@smstype and [smsdate] Between @fromdate And @todate And [shiftname]=@shiftname And logtable.[std]=@std And logtable.[div]=@div and [fullname]=@studentname And smsstatus=1;
END
END
