ALTER TABLE smsLog ADD shift VARCHAR(100)
GO

ALTER TABLE smsLog ADD punchtype INT
GO

ALTER TABLE smsLog ADD sentby VARCHAR(100) 
GO

ALTER TABLE smsLog ADD notificationtype VARCHAR(100) 
GO

ALTER TABLE smsLog ADD messagesent BIT
GO

ALTER TABLE smsLog ADD academicyear VARCHAR(100) 
GO