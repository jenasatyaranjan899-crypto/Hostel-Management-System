-- Hostel Management System database script
-- Run this in SQL Server Management Studio (SSMS) or your hosting SQL tool.

CREATE DATABASE HostelDB;
GO

USE HostelDB;
GO

CREATE TABLE Admin (
    AdminId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL
);

CREATE TABLE Rooms (
    RoomId INT IDENTITY(1,1) PRIMARY KEY,
    RoomNo NVARCHAR(20) NOT NULL UNIQUE,
    Capacity INT NOT NULL,
    MonthlyFee DECIMAL(10,2) NOT NULL
);

CREATE TABLE Students (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Address NVARCHAR(250) NULL,
    RoomId INT NULL FOREIGN KEY REFERENCES Rooms(RoomId),
    JoinDate DATE NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Payments (
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL FOREIGN KEY REFERENCES Students(StudentId),
    Amount DECIMAL(10,2) NOT NULL,
    PaymentMonth NVARCHAR(20) NOT NULL,
    PaymentDate DATE NOT NULL,
    Status NVARCHAR(20) NOT NULL CHECK (Status IN ('Paid', 'Pending'))
);

-- Default admin login. Change this password before using the project anywhere public.
INSERT INTO Admin (Username, Password) VALUES ('admin', 'CHANGE_ME');

-- Sample rooms
INSERT INTO Rooms (RoomNo, Capacity, MonthlyFee) VALUES ('101', 3, 5000);
INSERT INTO Rooms (RoomNo, Capacity, MonthlyFee) VALUES ('102', 2, 6000);
INSERT INTO Rooms (RoomNo, Capacity, MonthlyFee) VALUES ('103', 4, 4500);
