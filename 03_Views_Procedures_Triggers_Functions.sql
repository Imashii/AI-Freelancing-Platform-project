USE AIFreelancingDB;
GO


CREATE OR ALTER VIEW dbo.vw_FreelancerDetails
AS
SELECT *
FROM dbo.Freelancer;
GO


CREATE OR ALTER VIEW dbo.vw_ProjectDetails
AS
SELECT *
FROM dbo.Project;
GO


SELECT *
FROM dbo.vw_FreelancerDetails;
GO


SELECT *
FROM dbo.vw_ProjectDetails;
GO

GO

CREATE OR ALTER VIEW dbo.vw_AssignmentDetails
AS
SELECT *
FROM dbo.Assignment;
GO

SELECT *
FROM dbo.vw_AssignmentDetails;
GO

GO

CREATE OR ALTER VIEW dbo.vw_ContractDetails
AS
SELECT *
FROM dbo.Contract;
GO

SELECT *
FROM dbo.vw_ContractDetails;
GO

GO

CREATE OR ALTER VIEW dbo.vw_MilestoneDetails
AS
SELECT *
FROM dbo.Milestone;
GO

SELECT *
FROM dbo.vw_MilestoneDetails;
GO

GO

CREATE OR ALTER VIEW dbo.vw_ReviewDetails
AS
SELECT *
FROM dbo.Review;
GO

SELECT *
FROM dbo.vw_ReviewDetails;
GO

GO

CREATE OR ALTER PROCEDURE sp_GetAllFreelancers
AS
BEGIN
    SELECT *
    FROM Freelancer;
END;
GO

EXEC sp_GetAllFreelancers;
GO

GO

CREATE OR ALTER PROCEDURE sp_GetAllProjects
AS
BEGIN
    SELECT *
    FROM Project;
END;
GO

EXEC sp_GetAllProjects;
GO

GO

CREATE OR ALTER PROCEDURE sp_GetAllAssignments
AS
BEGIN
    SELECT *
    FROM Assignment;
END;
GO

EXEC sp_GetAllAssignments;
GO

GO

CREATE OR ALTER PROCEDURE sp_GetAllContracts
AS
BEGIN
    SELECT *
    FROM Contract;
END;
GO

EXEC sp_GetAllContracts;
GO

GO

CREATE OR ALTER PROCEDURE sp_GetAllMilestones
AS
BEGIN
    SELECT *
    FROM Milestone;
END;
GO

EXEC sp_GetAllMilestones;
GO

GO

CREATE OR ALTER PROCEDURE sp_GetAllReviews
AS
BEGIN
    SELECT *
    FROM Review;
END;
GO

EXEC sp_GetAllReviews;
GO

GO

CREATE OR ALTER TRIGGER trg_Freelancer_Insert
ON Freelancer
AFTER INSERT
AS
BEGIN
    PRINT 'New Freelancer Added Successfully';
END;
GO

GO

CREATE OR ALTER TRIGGER trg_Contract_Insert
ON Contract
AFTER INSERT
AS
BEGIN
    PRINT 'New Contract Added Successfully';
END;
GO

GO

CREATE OR ALTER TRIGGER trg_Milestone_Insert
ON Milestone
AFTER INSERT
AS
BEGIN
    PRINT 'New Milestone Added Successfully';
END;
GO

GO

CREATE OR ALTER TRIGGER trg_Review_Insert
ON Review
AFTER INSERT
AS
BEGIN
    PRINT 'New Review Added Successfully';
END;
GO

GO

CREATE OR ALTER FUNCTION dbo.fn_GetFreelancerCount()
RETURNS INT
AS
BEGIN
    DECLARE @Total INT;

    SELECT @Total = COUNT(*)
    FROM Freelancer;

    RETURN @Total;
END;
GO

SELECT dbo.fn_GetFreelancerCount() AS TotalFreelancers;
GO
GO

CREATE OR ALTER FUNCTION dbo.fn_GetProjectCount()
RETURNS INT
AS
BEGIN
    DECLARE @Total INT;

    SELECT @Total = COUNT(*)
    FROM Project;

    RETURN @Total;
END;
GO

SELECT dbo.fn_GetProjectCount() AS TotalProjects;
GO

GO

CREATE OR ALTER FUNCTION dbo.fn_GetAssignmentCount()
RETURNS INT
AS
BEGIN
    DECLARE @Total INT;

    SELECT @Total = COUNT(*)
    FROM Assignment;

    RETURN @Total;
END;
GO

SELECT dbo.fn_GetAssignmentCount() AS TotalAssignments;
GO

GO

CREATE OR ALTER FUNCTION dbo.fn_GetContractCount()
RETURNS INT
AS
BEGIN
    DECLARE @Total INT;

    SELECT @Total = COUNT(*)
    FROM Contract;

    RETURN @Total;
END;
GO

SELECT dbo.fn_GetContractCount() AS TotalContracts;
GO

GO

CREATE OR ALTER FUNCTION dbo.fn_GetMilestoneCount()
RETURNS INT
AS
BEGIN
    DECLARE @Total INT;

    SELECT @Total = COUNT(*)
    FROM Milestone;

    RETURN @Total;
END;
GO

SELECT dbo.fn_GetMilestoneCount() AS TotalMilestones;
GO

GO

CREATE OR ALTER FUNCTION dbo.fn_GetReviewCount()
RETURNS INT
AS
BEGIN
    DECLARE @Total INT;

    SELECT @Total = COUNT(*)
    FROM Review;

    RETURN @Total;
END;
GO

SELECT dbo.fn_GetReviewCount() AS TotalReviews;
GO

GO

SELECT name, type_desc
FROM sys.objects
WHERE type IN ('V', 'P', 'TR', 'FN')
ORDER BY type_desc, name;
GO