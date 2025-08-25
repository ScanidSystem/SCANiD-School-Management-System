
/****** Object:  StoredProcedure [dbo].[SP_Caste_Percentage_Report_College]    Script Date: 25/07/2024 07:45:14 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_Caste_Percentage_Report_College]
(
	@std nvarchar(100),
	@div nvarchar(100),
	@academicyear nvarchar(100)
)
As
BEGIN
	SET NOCOUNT ON
	DECLARE @percentage nvarchar(255)
	DECLARE  @minval decimal(7,2)
	DECLARE @maxval decimal(7,2)

	CREATE TABLE #TEMP1
	(
		std varchar(255),
		div varchar(255),
		grno varchar(255),
		fullname varchar(255),
		GENDER VARCHAR(255),
		CATEGORY varchar(255),
		academicyear varchar(255),
		percentage decimal(7,2)
    
	);

	CREATE TABLE #TEMP2
	(
		[PERCENT] varchar(255),
		SC_BOYS INT,
		SC_GIRLS INT,
		ST_BOYS INT,
		ST_GIRLS INT,
		VJNT_BOYS INT,
		VJNT_GIRLS INT,
		OBC_BOYS INT,
		OBC_GIRLS INT,
		OPEN_BOYS INT,
		OPEN_GIRLS INT,
		BC_BOYS INT,
		BC_GIRLS INT,
		TOTAL_BOYS as (SC_BOYS+ST_BOYS+VJNT_BOYS+OBC_BOYS+OPEN_BOYS+BC_BOYS),
		TOTAL_GIRLS as (SC_GIRLS+ST_GIRLS+VJNT_GIRLS+OBC_GIRLS+OPEN_GIRLS+BC_GIRLS)
    
	);

	CREATE TABLE #SAMPLE_TBL
	(	
		percentage nvarchar(255),
		minval decimal(7,2),
		maxval decimal(7,2)
	)

	insert into #SAMPLE_TBL values('Less than 35',0,34.49),('35 to 40%',34.50,40.49),
	('41 to 50%',40.50,50.49),('51 to 60%',50.50,60.49),('61 to 70%',60.50,70.49),
	('71 to 80%',70.50,80.49),('81 to 90%',80.50,90.49),('91 to 100%',90.50,100);


	INSERT INTO #TEMP1
	select Distinct sm.std,sm.div,sm.grno,sm.fullname,sm.GENDER,sm.CATEGORY,sm.academicyear,isnull(mp.percentage,0) as percentage
	From StudentMaster sm
	Left Join StudentPercentage mp
	on sm.std=mp.std and sm.GRNO=mp.Grno and sm.academicyear=mp.academicyear
	where sm.academicyear=@academicyear and sm.std=@std and sm.div=@div



	DECLARE cur CURSOR FOR SELECT percentage,minval,maxval FROM #SAMPLE_TBL
	OPEN cur
	FETCH NEXT FROM cur INTO @percentage, @minval,@maxval

	WHILE @@FETCH_STATUS = 0 
	BEGIN
		INSERT INTO #TEMP2
		Select @percentage AS [PERCENT],
		(select Count(*) From #TEMP1 A where A.percentage Between @minval and @maxval and A.GENDER='M' AND A.CATEGORY LIKE 'SC%') AS SC_BOYS,
		(select Count(*) From #TEMP1 A where A.percentage Between @minval and @maxval and A.GENDER='F' AND A.CATEGORY LIKE 'SC%') AS SC_GIRLS,
		(select Count(*) From #TEMP1 A where A.percentage Between @minval and @maxval and A.GENDER='M' AND A.CATEGORY LIKE 'ST%') AS ST_BOYS,
		(select Count(*) From #TEMP1 A where A.percentage Between @minval and @maxval and A.GENDER='F' AND A.CATEGORY LIKE 'ST%') AS ST_GIRLS,
		(select Count(*) From #TEMP1 A where A.percentage Between @minval and @maxval and A.GENDER='M' AND (A.CATEGORY LIKE 'VJ%' OR A.CATEGORY LIKE 'NT%')) AS VJNT_BOYS,
		(select Count(*) From #TEMP1 A where A.percentage Between @minval and @maxval and A.GENDER='F' AND (A.CATEGORY LIKE 'VJ%' OR A.CATEGORY LIKE 'NT%')) AS VJNT_GIRLS,
		(select Count(*) From #TEMP1 A where A.percentage Between @minval and @maxval and A.GENDER='M' AND A.CATEGORY LIKE 'OBC') AS OBC_BOYS,
		(select Count(*) From #TEMP1 A where A.percentage Between @minval and @maxval and A.GENDER='F' AND A.CATEGORY LIKE 'OBC') AS OBC_GIRLS,
		(select Count(*) From #TEMP1 A where A.percentage Between @minval and @maxval and A.GENDER='M' AND A.CATEGORY NOT LIKE 'SC%' AND A.CATEGORY NOT LIKE 'ST%' AND A.CATEGORY NOT LIKE 'VJ%' AND A.CATEGORY NOT LIKE 'NT%' AND A.CATEGORY NOT LIKE 'OBC' AND A.CATEGORY NOT LIKE 'SBC') AS OPEN_BOYS,
		(select Count(*) From #TEMP1 A where A.percentage Between @minval and @maxval and A.GENDER='F' AND A.CATEGORY NOT LIKE 'SC%' AND A.CATEGORY NOT LIKE 'ST%' AND A.CATEGORY NOT LIKE 'VJ%' AND A.CATEGORY NOT LIKE 'NT%' AND A.CATEGORY NOT LIKE 'OBC' AND A.CATEGORY NOT LIKE 'SBC') AS OPEN_GIRLS,
		(select Count(*) From #TEMP1 A where A.percentage Between @minval and @maxval and A.GENDER='M' AND A.CATEGORY LIKE 'SBC') AS BC_BOYS,
		(select Count(*) From #TEMP1 A where A.percentage Between @minval and @maxval and A.GENDER='F' AND A.CATEGORY LIKE 'SBC') AS BC_GIRLS
		FETCH NEXT FROM cur INTO @percentage, @minval,@maxval

	END

	CLOSE cur    
	DEALLOCATE cur


	--INSERT INTO #TEMP2
	--Select '35 to 40%' AS PERCENTAGE,
	--(select Count(*) From #TEMP1 A where A.percentage Between 35.00 and 40.99 and A.GENDER='M' AND A.CATEGORY LIKE 'SC%') AS SC_BOYS,
	--(select Count(*) From #TEMP1 A where A.percentage Between 35.00 and 40.99 and A.GENDER='F' AND A.CATEGORY LIKE 'SC%') AS SC_GIRLS,
	--(select Count(*) From #TEMP1 A where A.percentage Between 35.00 and 40.99 and A.GENDER='M' AND A.CATEGORY LIKE 'ST%') AS ST_BOYS,
	--(select Count(*) From #TEMP1 A where A.percentage Between 35.00 and 40.99 and A.GENDER='F' AND A.CATEGORY LIKE 'ST%') AS ST_GIRLS,
	--(select Count(*) From #TEMP1 A where A.percentage Between 35.00 and 40.99 and A.GENDER='M' AND (A.CATEGORY LIKE 'VJ%' OR A.CATEGORY LIKE 'NT%')) AS VJNT_BOYS,
	--(select Count(*) From #TEMP1 A where A.percentage Between 35.00 and 40.99 and A.GENDER='F' AND (A.CATEGORY LIKE 'VJ%' OR A.CATEGORY LIKE 'NT%')) AS VJNT_GIRLS,
	--(select Count(*) From #TEMP1 A where A.percentage Between 35.00 and 40.99 and A.GENDER='M' AND A.CATEGORY LIKE 'OBC') AS OBC_BOYS,
	--(select Count(*) From #TEMP1 A where A.percentage Between 35.00 and 40.99 and A.GENDER='F' AND A.CATEGORY LIKE 'OBC') AS OBC_GIRLS,
	--(select Count(*) From #TEMP1 A where A.percentage Between 35.00 and 40.99 and A.GENDER='M' AND A.CATEGORY NOT LIKE 'SC%' AND A.CATEGORY NOT LIKE 'ST%' AND A.CATEGORY NOT LIKE 'VJ%' AND A.CATEGORY NOT LIKE 'NT%' AND A.CATEGORY NOT LIKE 'OBC') AS OPEN_BOYS,
	--(select Count(*) From #TEMP1 A where A.percentage Between 35.00 and 40.99 and A.GENDER='F' AND A.CATEGORY NOT LIKE 'SC%' AND A.CATEGORY NOT LIKE 'ST%' AND A.CATEGORY NOT LIKE 'VJ%' AND A.CATEGORY NOT LIKE 'NT%' AND A.CATEGORY NOT LIKE 'OBC') AS OPEN_GIRLS




	SELECT * FROM #TEMP2

END