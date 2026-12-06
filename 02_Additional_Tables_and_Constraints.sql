USE AIFreelancingDB;
GO

CREATE TABLE Project_Requirement (
    Requirement_ID INT IDENTITY(1,1) PRIMARY KEY,
    Project_ID INT NOT NULL,
    Skill_ID INT NOT NULL,
    Requirement_Description NVARCHAR(500),

    CONSTRAINT FK_Project_Requirement_Project
    FOREIGN KEY (Project_ID)
    REFERENCES Project(Project_ID),

    CONSTRAINT FK_Project_Requirement_Skill
    FOREIGN KEY (Skill_ID)
    REFERENCES Skill(Skill_ID)
);
GO
SELECT
    COLUMN_NAME,
    DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Contract';
SELECT * FROM Contract;
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME = 'Assignment';
USE AIFreelancingDB;
GO

CREATE TABLE Assignment (
    Assignment_ID INT IDENTITY(1,1) PRIMARY KEY,
    Proposal_ID INT NOT NULL,
    Assigned_Date DATE NOT NULL,
    Status VARCHAR(30) NOT NULL,

    CONSTRAINT FK_Assignment_Proposal
    FOREIGN KEY (Proposal_ID)
    REFERENCES Proposal(Proposal_ID)
);
GO
SELECT COLUMN_NAME, DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Assignment';
EXEC sp_helpconstraint 'Contract';
ALTER TABLE Contract
ADD Assignment_ID INT NULL;
SELECT COLUMN_NAME, DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Contract';
ALTER TABLE Contract
ADD CONSTRAINT FK_Contract_Assignment
FOREIGN KEY (Assignment_ID)
REFERENCES Assignment(Assignment_ID);
EXEC sp_helpconstraint 'Contract';
SELECT * FROM Assignment;
SELECT
    Contract_ID,
    Proposal_ID,
    Assignment_ID
FROM Contract;
SELECT * FROM Proposal;
SELECT * FROM Assignment;
SELECT Assignment_ID, Proposal_ID, Assigned_Date, Status
FROM Assignment;
SELECT 
    Contract_ID,
    Proposal_ID,
    Assignment_ID
FROM Contract;
USE AIFreelancingDB;
GO

SELECT * FROM Assignment;
SELECT COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Contract';