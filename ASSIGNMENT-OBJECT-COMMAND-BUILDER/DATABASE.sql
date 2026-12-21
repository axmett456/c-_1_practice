CREATE DATABASE StudentDB;
GO

USE StudentDB
GO

CREATE TABLE Students
(
    StudentID  INT    PRIMARY KEY IDENTITY(1,1),
    Name       VARCHAR(50) NOT NULL,
    Department VARCHAR(50) NOT NULL,
    Age        INT NOT NULL,
    Phone      VARCHAR(20) NULL UNIQUE
)


GO

INSERT INTO Students (Name, Department, Age, Phone)
VALUES ('hanna', 'IT', 21, '610000001'),
       ('ahmed', 'Computer Science', 22, '610000002'),
       ('aweys', 'IT', 20, '610000003');
GO

select * from Students