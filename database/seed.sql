-- =====================================================
-- Hotell Blåklockan – testdata
-- Kör EFTER schema.sql. "Idag" i testdatan = 2026-12-02
-- =====================================================

-- ---------- Standard (Quantity = antal Room-rader nedan) ----------
INSERT INTO Standard (Id, Description, Beds, Price, Quantity) VALUES
(1, 'Enkelrum',    1,  895.00, 2),
(2, 'Dubbelrum',   2, 1295.00, 3),
(3, 'Familjerum',  4, 1895.00, 2),
(4, 'Svit',        2, 3495.00, 1);

-- ---------- Room ----------
INSERT INTO Room (Id, RoomNumber, StandardId) VALUES
(1, '101', 1),
(2, '102', 1),
(3, '201', 2),
(4, '202', 2),
(5, '203', 2),
(6, '301', 3),
(7, '302', 3),
(8, '401', 4);

-- ---------- Customer (PhoneNumber: endast siffror) ----------
INSERT INTO Customer (Id, Name, PhoneNumber, Email) VALUES
(1, 'Anna Lindqvist',  '0701234567', 'anna.lindqvist@example.com'),
(2, 'Erik Johansson',  '0702345678', 'erik.j@example.com'),
(3, 'Sara Nilsson',    '0733456789', NULL),
(4, 'Mohammed Ali',    '0764567890', 'm.ali@example.com'),
(5, 'Lena Berg',       '0705678901', NULL),
(6, 'Johan Ek',        '0726789012', 'johan.ek@example.com'),
(7, 'Fatima Hassan',   '0737890123', 'fatima.h@example.com'),
(8, 'Oskar Holm',      '0708901234', NULL);

-- ---------- Booking ----------
INSERT INTO Booking (Id, CustomerId, Status, Price) VALUES
(1,  1, 'Confirmed',  5180.00),   -- Dubbel 10–14 dec
(2,  2, 'Confirmed',  2590.00),   -- Dubbel 14–16 dec
(3,  3, 'Confirmed',  3885.00),   -- Dubbel 5–8 dec
(4,  4, 'Cancelled',  3885.00),   -- Dubbel 12–15 dec (AVBOKAD)
(5,  5, 'Confirmed',   895.00),   -- Enkel 10–11 dec
(6,  6, 'Confirmed',   895.00),   -- Enkel 11–12 dec
(7,  7, 'Confirmed',  1790.00),   -- Enkel 12–14 dec
(8,  1, 'Confirmed',  3885.00),   -- Dubbel 1–4 dec, INCHECKAD nu
(9,  7, 'Confirmed', 11370.00),   -- 2 x Familj 20–23 dec
(10, 8, 'Confirmed',  6990.00),   -- Svit 20–22 nov, utcheckad (historik)
(11, 2, 'Confirmed',  5180.00),   -- Dubbel 1–5 dec, utcheckad TIDIGT 2 dec
(12, 3, 'Confirmed',  1790.00),   -- Enkel 15–17 nov, utcheckad (historik)
(13, 6, 'Confirmed', 13980.00);   -- Svit 20–24 dec (svit fullbokad)

-- ---------- RoomToBooking ----------
INSERT INTO RoomToBooking (RoomId, StandardId, BookingId, BookedArrival, BookedCheckOut, GuestCount, CheckIn, CheckOut) VALUES
(NULL, 2, 1,  '2026-12-10', '2026-12-14', 2, NULL, NULL),
(NULL, 2, 2,  '2026-12-14', '2026-12-16', 2, NULL, NULL),
(NULL, 2, 3,  '2026-12-05', '2026-12-08', 1, NULL, NULL),
(NULL, 2, 4,  '2026-12-12', '2026-12-15', 2, NULL, NULL),
(NULL, 1, 5,  '2026-12-10', '2026-12-11', 1, NULL, NULL),
(NULL, 1, 6,  '2026-12-11', '2026-12-12', 1, NULL, NULL),
(NULL, 1, 7,  '2026-12-12', '2026-12-14', 1, NULL, NULL),
(3,    2, 8,  '2026-12-01', '2026-12-04', 2, '2026-12-01 15:12:00', NULL),
(NULL, 3, 9,  '2026-12-20', '2026-12-23', 4, NULL, NULL),
(NULL, 3, 9,  '2026-12-20', '2026-12-23', 3, NULL, NULL),
(8,    4, 10, '2026-11-20', '2026-11-22', 2, '2026-11-20 14:30:00', '2026-11-22 10:45:00'),
(4,    2, 11, '2026-12-01', '2026-12-05', 2, '2026-12-01 16:00:00', '2026-12-02 09:30:00'),
(1,    1, 12, '2026-11-15', '2026-11-17', 1, '2026-11-15 18:20:00', '2026-11-17 11:00:00'),
(NULL, 4, 13, '2026-12-20', '2026-12-24', 2, NULL, NULL);

-- ---------- Review ----------
INSERT INTO Review (BookingId, Rating, Comment) VALUES
(10, 5, 'Fantastisk svit och trevlig personal!'),
(12, 3, 'Okej rum men lite lyhört.');

-- ---------- Optional ----------
INSERT INTO Optional (Id, Description, Price) VALUES
(1, 'Frukost',          145.00),
(2, 'Spa',              395.00),
(3, 'Sen utcheckning',  250.00);

-- ---------- OptionalBooking ----------
INSERT INTO OptionalBooking (BookingId, OptionalId, BookedTime, GuestCount, Comment) VALUES
(8,  1, '2026-12-02 08:00:00', 2, NULL),
(8,  2, '2026-12-03 15:00:00', 2, 'Parbehandling'),
(10, 3, '2026-11-22 12:00:00', 2, NULL);

-- =====================================================
-- TESTFALL – vad sökningen ska ge
-- =====================================================
-- Dubbelrum (3 st), 13–14 dec:
--   Bokning 1 (10–14)  räknas          -> överlappar
--   Bokning 2 (14–16)  räknas INTE     -> börjar dagen man åker (fall C)
--   Bokning 3 (5–8)    räknas INTE     -> före perioden
--   Bokning 4 (12–15)  räknas INTE     -> Cancelled
--   => 1 bokat, 2 lediga
--
-- Dubbelrum, 3–4 dec:
--   Bokning 8  räknas          -> incheckad, CheckOut IS NULL
--   Bokning 11 räknas INTE     -> utcheckad tidigt (CheckOut har värde)
--   => 1 bokat, 2 lediga
--
-- Enkelrum (2 st), 10–14 dec (natt-för-natt-testet):
--   Bokning 5, 6, 7 överlappar alla perioden (3 st > 2 rum)
--   men max EN bokning per natt
--   => enkel räkning säger "fullt", natt-för-natt säger 1 ledigt
--
-- Svit (1 st), 21–22 dec:
--   Bokning 13 räknas -> 0 lediga (fullbokat)
--
-- Incheckade just nu (brandlista): bokning 8, rum 201, Anna Lindqvist
-- Telefon 0701234567: bokning 1 och 8
