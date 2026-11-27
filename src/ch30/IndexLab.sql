CREATE TABLE dbo.IndexLab (
    Id INT PRIMARY KEY,
    GuestId INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL);

WITH n AS (
    SELECT TOP (10000)
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS i
    FROM sys.all_objects a CROSS JOIN sys.all_objects b)
INSERT dbo.IndexLab
SELECT i, i % 1000, 100.00 FROM n;

SET STATISTICS IO ON;
SET STATISTICS TIME ON;
SELECT Id, Amount FROM dbo.IndexLab WHERE GuestId = 42;

CREATE INDEX IX_IndexLab_GuestId ON dbo.IndexLab(GuestId) INCLUDE (Amount);
SELECT Id, Amount FROM dbo.IndexLab WHERE GuestId = 42;
