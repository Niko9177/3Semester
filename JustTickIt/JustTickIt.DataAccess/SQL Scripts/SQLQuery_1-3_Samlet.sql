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


INSERT INTO [User] (name, phoneNo, email) VALUES
('Gitte Lotte', '97313082', 'Gitte.Lotte@gmail.com'),   -- userId = 1
('Karl Emil', '28031379', 'Karlemil@gmail.com'),        -- userId = 2
('Admin Person', '12345678', 'admin@ticketit.com'),     -- userId = 3
('Gitte Emilie', '87654321', 'Gitte.Emilie@gmail.com'),	-- userId = 4
('Karl Lars', '82635129', 'Karllars@gmail.com'),        -- userId = 5
('Lars Lotte', '73345842', 'Lars.Lotte@gmail.com');		-- userId = 6


INSERT INTO Customer (customerId) VALUES
(1),
(2),
(4),
(5),
(6);

INSERT INTO Administrator (adminId) VALUES
(3);

INSERT INTO Stage (capacity) VALUES 
(500);

INSERT INTO Performance (title, basisPrice, description) VALUES
('Hamilton', 400.00,
 'Hit-musicalen om de amerikanske founding fathers lavet om til en rap-musical. Oprindeligt af Lin Manuel Miranda'),
('Klods Hans', 150.00,	
'Teater for hele familien baseret på H.C. Andersens eventyr'),
('Romeo og Julie', 300.00,
 'William Shakespeares tragedie nyfortolket endnu en gang i en teaterforestilling af fest og farver');

INSERT INTO [Order] (customerId, orderDate, totalAmount) VALUES
(1, '2026-03-30', 1200.00),
(2, '2026-03-30', 900.00),
(4, '2026-03-30', 300.00),
(5, '2026-03-30', 500.00),
(6, '2026-03-30', 100.00);


INSERT INTO Section (sectionType, surcharge, stageNo) VALUES
('Section A', 0.00, 1),
('Section B', 50.00, 1),
('Section C', 100.00, 1);

INSERT INTO PerformanceItem (date, performanceStart, performanceEnd, performanceId, stageNo) VALUES
('2026-06-01', '19:00', '21:30', 1, 1),
('2026-06-02', '12:00', '14:30', 1, 1),
('2026-06-02', '19:00', '21:30', 1, 1),
('2026-06-10', '13:00', '14:30', 2, 1),
('2026-06-12', '14:30', '16:00', 2, 1),
('2026-06-12', '17:30', '19:00', 2, 1),
('2026-06-12', '14:30', '16:00', 3, 1),
('2026-06-12', '17:30', '19:00', 3, 1);

INSERT INTO Seat (seatNo, sectionId) VALUES
(1, 3),
(2, 3),
(3, 3),
(4, 2),
(5, 2),
(6, 2),
(7, 1),
(8, 1),
(9, 1);

INSERT INTO Ticket (seatNo, pItemId, orderId) VALUES 
(1, 1, 1), 
(2, 1, 1), 
(3, 1, 1), 
(4, 1, 2), 
(5, 1, 2),
(2, 2, 3), 
(3, 3, 4), 
(4, 4, 5), 
(5, 4, 5); 

SELECT * FROM [User];
SELECT * FROM Customer;
SELECT * FROM Administrator;
SELECT * FROM [Order];
SELECT * FROM Performance;
SELECT * FROM PerformanceItem;
SELECT * FROM Seat;
SELECT * FROM Section;
SELECT * FROM Ticket;
SELECT * FROM [User];


