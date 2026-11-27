SELECT g.GuestId, g.Name, r.ReservationId
FROM Guests AS g LEFT JOIN Reservations AS r
ON g.GuestId = r.GuestId;

CREATE INDEX IX_Reservations_GuestId ON Reservations(GuestId);
SELECT g.GuestId, g.Name, r.ReservationId
FROM Guests AS g LEFT JOIN Reservations AS r
ON g.GuestId = r.GuestId;
