CREATE TABLE Guests (
    GuestId INT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL);
CREATE TABLE Rooms (
    RoomId INT PRIMARY KEY,
    RoomNumber VARCHAR(10) NOT NULL UNIQUE);
CREATE TABLE Reservations (
    ReservationId INT PRIMARY KEY,
    GuestId INT NOT NULL REFERENCES Guests(GuestId));
CREATE TABLE ReservationRooms (
    ReservationId INT REFERENCES Reservations(ReservationId),
    RoomId INT REFERENCES Rooms(RoomId),
    PRIMARY KEY (ReservationId, RoomId));

INSERT INTO Guests VALUES (1, 'Alex');
INSERT INTO Rooms VALUES (101, '101'), (102, '102');
INSERT INTO Reservations VALUES (10, 1);
INSERT INTO ReservationRooms VALUES (10, 101), (10, 102);

SELECT g.Name, r.RoomNumber
FROM Guests g
JOIN Reservations b ON b.GuestId = g.GuestId
JOIN ReservationRooms br ON br.ReservationId = b.ReservationId
JOIN Rooms r ON r.RoomId = br.RoomId
ORDER BY r.RoomId;
