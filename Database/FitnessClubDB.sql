CREATE DATABASE IF NOT EXISTS FitnessClubDB;

USE FitnessClubDB;

CREATE TABLE IF NOT EXISTS MembershipPlans (
    PlanID INT AUTO_INCREMENT PRIMARY KEY,
    PlanName VARCHAR(50) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    DurationMonths INT NOT NULL
);

CREATE TABLE IF NOT EXISTS Members (
    MemberID INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Phone VARCHAR(20),
    Email VARCHAR(100),
    PlanID INT,
    StartDate DATE,
    EndDate DATE,
    FOREIGN KEY (PlanID)
        REFERENCES MembershipPlans(PlanID)
);

CREATE TABLE IF NOT EXISTS Payments (
    PaymentID INT AUTO_INCREMENT PRIMARY KEY,
    MemberID INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    PaymentDate DATE NOT NULL,
    Description VARCHAR(255),
    FOREIGN KEY (MemberID)
        REFERENCES Members(MemberID)
);

INSERT INTO MembershipPlans
(PlanName, Price, DurationMonths)
VALUES
('1 сарын эрх', 80000, 1),
('3 сарын эрх', 210000, 3),
('6 сарын эрх', 390000, 6),
('12 сарын эрх', 720000, 12);
