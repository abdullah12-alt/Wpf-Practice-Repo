CREATE DATABASE StudentRegistrationMvcDb
GO

USE StudentRegistrationMvcDb
GO

CREATE Table Courses
(
	Id INT IDENTITY(1,1) PRIMARY KEY,
	Name NVARCHAR(100) NOT NULL UNIQUE,
	Code NVARCHAR(20) NOT NULL UNIQUE,
	DurationMonths INT NOT NULL CHECK (DurationMonths > 0)
);

GO
CREATE Table Students (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	FirstName NVARCHAR(50) NOT NULL,
	LastName NVARCHAR(50) NOT NULL,
	Email NVARCHAR(100) NOT NULL UNIQUE,
	Phone NVARCHAR(15) NULL,
	DateOfBirth DATE NOT NULL,
	Gender NVARCHAR(10) NOT NULL,
	Address NVARCHAR(200) NULL,
	CourseId INT NOT NULL
		CONSTRAINT FK_Student_Courses FOREIGN KEY REFERENCES Courses(Id), 
	EnrollmentDate DATETIME NOT NULL DEFAULT GETDATE(),
	IsActive BIT NOT NULL DEFAULT 1
);

GO
INSERT INTO Courses (Name, Code, DurationMonths)
VALUES ('Computer Science', 'CS101', 12),
('Business and Management', 'BM202', 6),
('Advanced Mathematics', 'AM101', 12);

GO
INSERT INTO Students (FirstName, LastName, Email, Phone, DateOfBirth, Gender, Address, CourseId)
VALUES ('Hamza', 'Shahid', 'hmzshd.ialic@gmail.com', '+1234567890', '2002-01-02', 'Male', 'Lahore', 1),
('Jane', 'Doe', 'jane@doe.com', '+0987654321', '2000-01-01', 'Female', '-', 2);