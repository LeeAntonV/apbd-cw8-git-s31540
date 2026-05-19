IF DB_ID(N'TestDB') IS NULL
BEGIN
    CREATE DATABASE TestDB;
END
GO

USE TestDB;
GO

CREATE TABLE Students
(
    IdStudent INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Students PRIMARY KEY,
    IndexNumber NVARCHAR(20) NOT NULL CONSTRAINT UQ_Students_IndexNumber UNIQUE,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(200) NOT NULL CONSTRAINT UQ_Students_Email UNIQUE,
    IsActive BIT NOT NULL CONSTRAINT DF_Students_IsActive DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Students_CreatedAt DEFAULT SYSUTCDATETIME()
);

CREATE TABLE Courses
(
    IdCourse INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Courses PRIMARY KEY,
    Code NVARCHAR(20) NOT NULL CONSTRAINT UQ_Courses_Code UNIQUE,
    Name NVARCHAR(200) NOT NULL,
    Credits INT NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Courses_IsActive DEFAULT 1
);

CREATE TABLE Enrollments
(
    IdEnrollment INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Enrollments PRIMARY KEY,
    IdStudent INT NOT NULL,
    IdCourse INT NOT NULL,
    Status NVARCHAR(30) NOT NULL,
    EnrolledAt DATETIME2 NOT NULL CONSTRAINT DF_Enrollments_EnrolledAt DEFAULT SYSUTCDATETIME(),
    CompletedAt DATETIME2 NULL,
    CONSTRAINT FK_Enrollments_Students FOREIGN KEY (IdStudent) REFERENCES Students(IdStudent),
    CONSTRAINT FK_Enrollments_Courses FOREIGN KEY (IdCourse) REFERENCES Courses(IdCourse),
    CONSTRAINT UQ_Enrollments_StudentCourse UNIQUE (IdStudent, IdCourse),
    CONSTRAINT CK_Enrollments_Status CHECK (Status IN (N'Active', N'Completed', N'Dropped'))
);

CREATE TABLE Assignments
(
    IdAssignment INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Assignments PRIMARY KEY,
    IdCourse INT NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    DueDate DATETIME2 NOT NULL,
    MaxPoints DECIMAL(5,2) NOT NULL,
    IsPublished BIT NOT NULL CONSTRAINT DF_Assignments_IsPublished DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Assignments_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Assignments_Courses FOREIGN KEY (IdCourse) REFERENCES Courses(IdCourse),
    CONSTRAINT CK_Assignments_MaxPoints CHECK (MaxPoints > 0)
);

CREATE TABLE Submissions
(
    IdSubmission INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Submissions PRIMARY KEY,
    IdStudent INT NOT NULL,
    IdAssignment INT NOT NULL,
    RepositoryUrl NVARCHAR(500) NOT NULL,
    SubmittedAt DATETIME2 NOT NULL CONSTRAINT DF_Submissions_SubmittedAt DEFAULT SYSUTCDATETIME(),
    Status NVARCHAR(30) NOT NULL,
    Score DECIMAL(5,2) NULL,
    Feedback NVARCHAR(1000) NULL,
    CONSTRAINT FK_Submissions_Students FOREIGN KEY (IdStudent) REFERENCES Students(IdStudent),
    CONSTRAINT FK_Submissions_Assignments FOREIGN KEY (IdAssignment) REFERENCES Assignments(IdAssignment),
    CONSTRAINT UQ_Submissions_StudentAssignment UNIQUE (IdStudent, IdAssignment),
    CONSTRAINT CK_Submissions_Status CHECK (Status IN (N'Submitted', N'Late', N'Graded')),
    CONSTRAINT CK_Submissions_Score CHECK (Score IS NULL OR Score >= 0)
);
GO

INSERT INTO Students (IndexNumber, FirstName, LastName, Email, IsActive)
VALUES
    (N's10001', N'Anna', N'Kowalska', N'anna.kowalska@students.example.edu', 1),
    (N's10002', N'Jan', N'Nowak', N'jan.nowak@students.example.edu', 1),
    (N's10003', N'Maria', N'Zielinska', N'maria.zielinska@students.example.edu', 1),
    (N's10004', N'Piotr', N'Wisniewski', N'piotr.wisniewski@students.example.edu', 0),
    (N's10005', N'Ewa', N'Lewandowska', N'ewa.lewandowska@students.example.edu', 1);

INSERT INTO Courses (Code, Name, Credits, IsActive)
VALUES
    (N'APBD', N'Database Applications', 5, 1),
    (N'ALG', N'Algorithms and Data Structures', 6, 1),
    (N'WEB', N'Web API Design', 4, 1),
    (N'OLD101', N'Legacy Systems', 3, 0);

INSERT INTO Enrollments (IdStudent, IdCourse, Status, CompletedAt)
VALUES
    (1, 1, N'Active', NULL),
    (1, 3, N'Completed', DATEADD(day, -30, SYSUTCDATETIME())),
    (2, 1, N'Active', NULL),
    (2, 2, N'Active', NULL),
    (3, 2, N'Dropped', NULL),
    (3, 3, N'Active', NULL),
    (4, 1, N'Active', NULL),
    (5, 1, N'Completed', DATEADD(day, -10, SYSUTCDATETIME())),
    (5, 2, N'Active', NULL);

INSERT INTO Assignments (IdCourse, Title, Description, DueDate, MaxPoints, IsPublished)
VALUES
    (1, N'EF Core Database First', N'Scaffold a model from SQL Server and implement REST endpoints.', DATEADD(day, 7, SYSUTCDATETIME()), 30, 1),
    (1, N'LINQ Projections', N'Prepare read models with AsNoTracking and projections.', DATEADD(day, -2, SYSUTCDATETIME()), 20, 1),
    (2, N'Graph Traversal', N'Implement BFS and DFS.', DATEADD(day, 14, SYSUTCDATETIME()), 25, 1),
    (2, N'Dynamic Programming', N'Solve selected optimization problems.', DATEADD(day, 21, SYSUTCDATETIME()), 35, 0),
    (3, N'HTTP Status Codes', N'Build predictable REST responses.', DATEADD(day, 5, SYSUTCDATETIME()), 15, 1);

INSERT INTO Submissions (IdStudent, IdAssignment, RepositoryUrl, SubmittedAt, Status, Score, Feedback)
VALUES
    (1, 2, N'https://github.com/anna/linq-projections', DATEADD(day, -3, SYSUTCDATETIME()), N'Graded', 18, N'Good projection usage.'),
    (2, 1, N'https://github.com/jan/db-first-api', DATEADD(day, -1, SYSUTCDATETIME()), N'Submitted', NULL, NULL),
    (5, 2, N'https://github.com/ewa/late-linq', DATEADD(hour, -12, SYSUTCDATETIME()), N'Late', NULL, NULL);
GO
