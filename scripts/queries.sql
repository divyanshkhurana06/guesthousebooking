-- GuestHouseBookings — useful queries for guesthouse.db
-- Run in Rider Database tool, DB Browser for SQLite, or: sqlite3 guesthouse.db < scripts/queries.sql

.headers on
.mode column

SELECT '=== TABLES ===' AS '';
SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%' AND name NOT LIKE '__EF%' ORDER BY name;

SELECT '' AS '';
SELECT '=== USERS ===' AS '';
SELECT UserId, EmployeeId, Name, Email, Role FROM Users;

SELECT '' AS '';
SELECT '=== GUEST HOUSES ===' AS '';
SELECT GuestHouseId, Name, Location, CheckInTime, CheckOutTime FROM GuestHouses;

SELECT '' AS '';
SELECT '=== ROOMS ===' AS '';
SELECT r.RoomId, g.Name AS GuestHouse, r.RoomNumber, r.RoomType, r.Status, r.PricePerNight
FROM Rooms r
JOIN GuestHouses g ON g.GuestHouseId = r.GuestHouseId
ORDER BY g.Name, r.RoomNumber;

SELECT '' AS '';
SELECT '=== BOOKINGS ===' AS '';
SELECT b.BookingId, u.Name AS Employee, r.RoomNumber AS Room, b.CheckInDate, b.CheckOutDate,
       b.Purpose, b.PaymentMethod, b.TotalAmount, b.Status, b.CancelReason
FROM Bookings b
JOIN Users u ON u.UserId = b.UserId
JOIN Rooms r ON r.RoomId = b.RoomId
ORDER BY b.BookingId DESC;

SELECT '' AS '';
SELECT '=== MIGRATIONS APPLIED ===' AS '';
SELECT MigrationId, ProductVersion FROM __EFMigrationsHistory ORDER BY MigrationId;
