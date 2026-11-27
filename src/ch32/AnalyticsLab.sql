CREATE TABLE HotelDailyFact (
    HotelId INT NOT NULL,
    StayDate DATE NOT NULL,
    Occupied INT NOT NULL,
    Available INT NOT NULL,
    Revenue DECIMAL(12,2) NOT NULL,
    PRIMARY KEY (HotelId, StayDate));

INSERT INTO HotelDailyFact VALUES (1, '2026-11-01', 80, 100, 12000);

SELECT SUM(Revenue) * 1.0 / NULLIF(SUM(Available), 0) AS RevPAR,
       SUM(Revenue) * 1.0 / NULLIF(SUM(Occupied), 0)  AS ADR
FROM HotelDailyFact;
