-- ============================================================
-- Student Management System — Initial Schema & Seed Data
-- Run after: dotnet ef database update
-- ============================================================

-- Departments
CREATE TABLE Departments (
    DepartmentId   INT IDENTITY(1,1) PRIMARY KEY,
    Name           NVARCHAR(100) NOT NULL,
    Code           NVARCHAR(10)  NOT NULL,
    Description    NVARCHAR(300)
);

-- Students
CREATE TABLE Students (
    StudentId      INT IDENTITY(1,1) PRIMARY KEY,
    FirstName      NVARCHAR(50)  NOT NULL,
    LastName       NVARCHAR(50)  NOT NULL,
    Email          NVARCHAR(100) NOT NULL,
    Phone          NVARCHAR(10)  NOT NULL,
    DateOfBirth    DATE          NOT NULL,
    Address        NVARCHAR(200) NOT NULL,
    DepartmentId   INT           NOT NULL REFERENCES Departments(DepartmentId),
    EnrollmentDate DATE          NOT NULL,
    AcademicYear   NVARCHAR(10)  NOT NULL,
    RollNumber     NVARCHAR(20)  NOT NULL,
    Status         NVARCHAR(20)  NOT NULL DEFAULT 'Active',
    Notes          NVARCHAR(500),
    CreatedAt      DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt      DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT UQ_Students_Email      UNIQUE (Email),
    CONSTRAINT UQ_Students_RollNumber UNIQUE (RollNumber)
);
CREATE INDEX IX_Students_DepartmentId ON Students(DepartmentId);
CREATE INDEX IX_Students_Status       ON Students(Status);

-- Courses
CREATE TABLE Courses (
    CourseId     INT IDENTITY(1,1) PRIMARY KEY,
    CourseCode   NVARCHAR(10)  NOT NULL UNIQUE,
    CourseName   NVARCHAR(100) NOT NULL,
    Credits      INT           NOT NULL,
    Description  NVARCHAR(300),
    DepartmentId INT           NOT NULL REFERENCES Departments(DepartmentId)
);

-- Enrollments
CREATE TABLE Enrollments (
    EnrollmentId INT IDENTITY(1,1) PRIMARY KEY,
    StudentId    INT          NOT NULL REFERENCES Students(StudentId) ON DELETE CASCADE,
    CourseId     INT          NOT NULL REFERENCES Courses(CourseId),
    EnrolledOn   DATETIME2    NOT NULL DEFAULT GETUTCDATE(),
    Status       NVARCHAR(20) NOT NULL DEFAULT 'Active'
);
CREATE INDEX IX_Enrollments_StudentId ON Enrollments(StudentId);
CREATE INDEX IX_Enrollments_CourseId  ON Enrollments(CourseId);

-- Grades
CREATE TABLE Grades (
    GradeId      INT IDENTITY(1,1) PRIMARY KEY,
    StudentId    INT           NOT NULL REFERENCES Students(StudentId) ON DELETE CASCADE,
    EnrollmentId INT           NOT NULL REFERENCES Enrollments(EnrollmentId),
    Marks        FLOAT         NOT NULL CHECK (Marks BETWEEN 0 AND 100),
    LetterGrade  NVARCHAR(2),
    Semester     NVARCHAR(20),
    RecordedAt   DATETIME2     NOT NULL DEFAULT GETUTCDATE()
);

-- ── Seed Data ──────────────────────────────────────────────────────────────
INSERT INTO Departments (Name, Code, Description) VALUES
    ('Computer Science',        'CS',  'Computing, algorithms, and software systems'),
    ('Information Technology',  'IT',  'IT infrastructure and management'),
    ('Electronics Engineering', 'ECE', 'Electronics and communication'),
    ('Mechanical Engineering',  'ME',  'Mechanical systems and design');

INSERT INTO Courses (CourseCode, CourseName, Credits, DepartmentId) VALUES
    ('CS101', 'Introduction to Programming',     4, 1),
    ('CS201', 'Data Structures & Algorithms',    4, 1),
    ('CS301', 'Database Management Systems',     3, 1),
    ('CS401', 'Web Application Development',     3, 1),
    ('IT201', 'Network Security',                3, 2),
    ('ECE101','Digital Electronics',             4, 3);
