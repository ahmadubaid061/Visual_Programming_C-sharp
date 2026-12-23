USE CollegeRecords;
GO

IF OBJECT_ID('dbo.Students', 'U') IS NOT NULL
    DROP TABLE dbo.Students;
GO

CREATE TABLE dbo.Students (
    StudentID int NOT NULL PRIMARY KEY,
    Name nvarchar(100) NOT NULL,
    Program nvarchar(50) NOT NULL,
    Semester int NOT NULL CONSTRAINT CK_Students_Semester CHECK (Semester BETWEEN 1 AND 8),
    Email nvarchar(100) NOT NULL CONSTRAINT UQ_Students_Email UNIQUE
);
GO

SELECT * FROM dbo.Students;