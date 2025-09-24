USE [EmployeeDB] 
GO

-- 1. Get employees with filters
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPersons')
    DROP PROCEDURE [dbo].[GetPersons]
GO

CREATE PROCEDURE [dbo].[GetPersons]
    @StatusId INT = NULL,
    @DepId INT = NULL,
    @PostId INT = NULL,
    @LastNamePart VARCHAR(100) = NULL
AS
BEGIN
    SELECT 
        p.id,
        p.last_name + ' ' + LEFT(p.first_name,1) + '. ' + LEFT(p.second_name,1) + '.' AS FullName,
        s.name AS StatusName,
        d.name AS DepName,
        po.name AS PostName,
        p.date_employ,
        p.date_uneploy
    FROM persons p
    INNER JOIN status s ON p.status = s.id
    INNER JOIN deps d ON p.id_dep = d.id
    INNER JOIN posts po ON p.id_post = po.id
    WHERE (@StatusId IS NULL OR p.status = @StatusId)
      AND (@DepId IS NULL OR p.id_dep = @DepId)
      AND (@PostId IS NULL OR p.id_post = @PostId)
      AND (@LastNamePart IS NULL OR p.last_name LIKE '%' + @LastNamePart + '%')
    ORDER BY p.last_name, p.first_name;
END;
GO

-- 2. Get hired employees statistics by day
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetEmployStats')
    DROP PROCEDURE [dbo].[GetEmployStats]
GO

CREATE PROCEDURE [dbo].[GetEmployStats]
    @StatusId INT,
    @DateFrom DATETIME,
    @DateTo DATETIME
AS
BEGIN
    SELECT 
        CAST(p.date_employ AS DATE) AS EmployDate,
        COUNT(*) AS EmployeeCount
    FROM persons p
    WHERE p.status = @StatusId
      AND p.date_employ BETWEEN @DateFrom AND @DateTo
    GROUP BY CAST(p.date_employ AS DATE)
    ORDER BY EmployDate;
END;
GO

-- 3. Get fired employees statistics by day
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetUnemployStats')
    DROP PROCEDURE [dbo].[GetUnemployStats]
GO

CREATE PROCEDURE [dbo].[GetUnemployStats]
    @StatusId INT,
    @DateFrom DATETIME,
    @DateTo DATETIME
AS
BEGIN
    SELECT 
        CAST(p.date_uneploy AS DATE) AS UnemployDate,
        COUNT(*) AS EmployeeCount
    FROM persons p
    WHERE p.status = @StatusId
      AND p.date_uneploy BETWEEN @DateFrom AND @DateTo
    GROUP BY CAST(p.date_uneploy AS DATE)
    ORDER BY UnemployDate;
END;
GO

PRINT 'All stored procedures created successfully!'
