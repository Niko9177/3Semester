CREATE TABLE [User] (
userId INT PRIMARY KEY IDENTITY(1,1),
name VARCHAR(30) NOT NULL,
email VARCHAR(MAX),
phoneNo VARCHAR(8)
);

CREATE TABLE Customer (
customerId INT PRIMARY KEY NOT NULL,
FOREIGN KEY(customerId) REFERENCES [User] (userId) 
);

CREATE TABLE Administrator (
adminId INT PRIMARY KEY NOT NULL,
FOREIGN KEY(adminId) REFERENCES [User] (userId)
);

CREATE TABLE Stage (
stageNo INT PRIMARY KEY IDENTITY(1,1),
capacity INT
);

CREATE TABLE Performance (
performanceId INT PRIMARY KEY IDENTITY(1,1),
title VARCHAR(MAX), 
basisPrice DECIMAL(10, 2),
description VARCHAR(MAX)
); 

CREATE TABLE [Order] (
orderId INT PRIMARY KEY IDENTITY(1,1),
customerId INT,
orderDate DATE,
totalAmount DECIMAL(10, 2), 
FOREIGN KEY(customerId) REFERENCES Customer (CustomerId)
);
CREATE TABLE Section (
sectionId INT PRIMARY KEY IDENTITY(1,1),
sectionType VARCHAR(20) CHECK (sectionType IN ('Section A', 'Section B', 'Section C')),
surcharge DECIMAL(10, 2),
stageNo INT,
FOREIGN KEY(stageNo) REFERENCES Stage(stageNo)
);
CREATE TABLE PerformanceItem ( 
performanceItemId INT PRIMARY KEY IDENTITY(1,1),
date DATE NOT NULL,
performanceStart TIME NOT NULL,
performanceEnd TIME NOT NULL,
performanceId INT,
stageNo INT,
FOREIGN KEY (performanceId) REFERENCES Performance(performanceId),
FOREIGN KEY (stageNo) REFERENCES Stage(stageNo)
);
CREATE TABLE Seat( 
seatNo INT PRIMARY KEY,
sectionId INT,
FOREIGN KEY(sectionId) REFERENCES Section(sectionId)
);

CREATE TABLE Ticket (
ticketId INT PRIMARY KEY IDENTITY(1,1),
seatNo INT,
pItemId INT,
orderId INT,
FOREIGN KEY(seatNo) REFERENCES Seat (seatNo),
FOREIGN KEY(pItemId) REFERENCES PerformanceItem(performanceItemId),
FOREIGN KEY(orderId) REFERENCES [Order](orderId),
CONSTRAINT unique_seat_performance UNIQUE (seatNo, pItemId)
);

