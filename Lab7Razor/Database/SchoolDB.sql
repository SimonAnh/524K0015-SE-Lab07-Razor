IF DB_ID(N'SchoolDB_524K0015_Lab7') IS NULL CREATE DATABASE [SchoolDB_524K0015_Lab7];
GO
USE [SchoolDB_524K0015_Lab7];
GO
IF OBJECT_ID(N'dbo.Departments',N'U') IS NULL CREATE TABLE dbo.Departments ([DepartmentID] int IDENTITY(1,1) PRIMARY KEY, [Name] nvarchar(50) NOT NULL, [Budget] decimal(18,2) NOT NULL, [StartDate] date NOT NULL);
GO
IF OBJECT_ID(N'dbo.Instructors',N'U') IS NULL CREATE TABLE dbo.Instructors ([InstructorID] int IDENTITY(1,1) PRIMARY KEY, [FirstName] nvarchar(50) NOT NULL, [LastName] nvarchar(50) NOT NULL, [HireDate] date NOT NULL);
GO
IF OBJECT_ID(N'dbo.Courses',N'U') IS NULL CREATE TABLE dbo.Courses ([CourseID] int IDENTITY(1,1) PRIMARY KEY, [Title] nvarchar(100) NOT NULL, [Credits] int NOT NULL, [DepartmentID] int NOT NULL REFERENCES Departments(DepartmentID));
GO
IF OBJECT_ID(N'dbo.Students',N'U') IS NULL CREATE TABLE dbo.Students ([StudentID] int IDENTITY(1,1) PRIMARY KEY, [FirstName] nvarchar(50) NOT NULL, [LastName] nvarchar(50) NOT NULL, [EnrollmentDate] date NOT NULL);
GO
IF OBJECT_ID(N'dbo.Enrollments',N'U') IS NULL CREATE TABLE dbo.Enrollments ([EnrollmentID] int IDENTITY(1,1) PRIMARY KEY, [CourseID] int NOT NULL REFERENCES Courses(CourseID), [StudentID] int NOT NULL REFERENCES Students(StudentID), [Grade] decimal(3,2) NULL);
GO
IF NOT EXISTS(SELECT 1 FROM Departments) INSERT Departments(Name,Budget,StartDate) VALUES (N'Computer Science',120000,'2023-01-01'),(N'Business Analytics',95000,'2024-01-01');
IF NOT EXISTS(SELECT 1 FROM Instructors) INSERT Instructors(FirstName,LastName,HireDate) VALUES (N'Minh',N'Nguyen','2020-08-15'),(N'Lan',N'Le','2021-09-01');
IF NOT EXISTS(SELECT 1 FROM Courses) INSERT Courses(Title,Credits,DepartmentID) SELECT N'Database Systems',3,MIN(DepartmentID) FROM Departments;
IF NOT EXISTS(SELECT 1 FROM Students) INSERT Students(FirstName,LastName,EnrollmentDate) VALUES (N'Hoàng Anh',N'Trần','2024-09-01'),(N'An',N'Nguyễn','2024-09-01'),(N'Linh',N'Lê','2025-09-01');
IF NOT EXISTS(SELECT 1 FROM Enrollments) INSERT Enrollments(CourseID,StudentID,Grade) SELECT MIN(c.CourseID),MIN(s.StudentID),3.5 FROM Courses c CROSS JOIN Students s;
GO
