-- =====================================================
-- Hotell Blåklockan – schema
-- Kör mot databasen yh_rebecca_finalboss
-- OBS: tar bort och skapar om alla tabeller (all data försvinner)
-- =====================================================

SET FOREIGN_KEY_CHECKS = 0;

DROP TABLE IF EXISTS OptionalBooking;
DROP TABLE IF EXISTS Optional;
DROP TABLE IF EXISTS Review;
DROP TABLE IF EXISTS RoomToBooking;
DROP TABLE IF EXISTS Booking;
DROP TABLE IF EXISTS Customer;
DROP TABLE IF EXISTS Room;
DROP TABLE IF EXISTS Standard;

SET FOREIGN_KEY_CHECKS = 1;

CREATE TABLE Standard (
    Id          INT            NOT NULL AUTO_INCREMENT,
    Description VARCHAR(128)   NOT NULL,
    Beds        INT            NOT NULL,
    Price       DECIMAL(10,2)  NOT NULL,
    Quantity    INT            NOT NULL,      -- antal rum av denna standard
    PRIMARY KEY (Id)
);

CREATE TABLE Room (
    Id          INT            NOT NULL AUTO_INCREMENT,
    RoomNumber  VARCHAR(128)   NOT NULL,
    StandardId  INT            NOT NULL,      -- int (inte varchar) så den matchar Standard.Id
    IsActive    BOOLEAN        NOT NULL DEFAULT TRUE,  -- FALSE när rummet är stängt, t.ex. vid renovering
    PRIMARY KEY (Id),
    FOREIGN KEY (StandardId) REFERENCES Standard(Id)
);

CREATE TABLE Customer (
    Id          INT            NOT NULL AUTO_INCREMENT,
    Name        VARCHAR(128)   NOT NULL,
    PhoneNumber VARCHAR(128)   NOT NULL,
    Email       VARCHAR(128)   NULL,
    PRIMARY KEY (Id)
);

CREATE TABLE Booking (
    Id          INT            NOT NULL AUTO_INCREMENT,
    CustomerId  INT            NOT NULL,
    Status      VARCHAR(128)   NOT NULL,      -- 'Confirmed' eller 'Cancelled'
    Price       DECIMAL(10,2)  NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (CustomerId) REFERENCES Customer(Id)
);

CREATE TABLE RoomToBooking (
    Id              INT        NOT NULL AUTO_INCREMENT,
    RoomId          INT        NULL,          -- NULL tills ett rum tilldelas (t.ex. vid incheckning)
    StandardId      INT        NOT NULL,      -- vilken rumstyp som är bokad
    BookingId       INT        NOT NULL,
    BookedArrival   DATE       NOT NULL,
    BookedCheckOut  DATE       NOT NULL,
    GuestCount      INT        NOT NULL,
    CheckIn         DATETIME   NULL,          -- sätts vid incheckning
    CheckOut        DATETIME   NULL,          -- sätts vid utcheckning
    PRIMARY KEY (Id),
    FOREIGN KEY (RoomId)     REFERENCES Room(Id),
    FOREIGN KEY (StandardId) REFERENCES Standard(Id),
    FOREIGN KEY (BookingId)  REFERENCES Booking(Id)
);

CREATE TABLE Review (
    BookingId   INT            NOT NULL,
    Rating      INT            NOT NULL,
    Comment     VARCHAR(500)   NOT NULL,
    PRIMARY KEY (BookingId),
    FOREIGN KEY (BookingId) REFERENCES Booking(Id)
);

CREATE TABLE Optional (
    Id          INT            NOT NULL AUTO_INCREMENT,
    Description VARCHAR(128)   NOT NULL,
    Price       DECIMAL(10,2)  NOT NULL,
    PRIMARY KEY (Id)
);

CREATE TABLE OptionalBooking (
    Id          INT            NOT NULL AUTO_INCREMENT,
    BookingId   INT            NOT NULL,
    OptionalId  INT            NOT NULL,
    BookedTime  DATETIME       NOT NULL,
    GuestCount  INT            NOT NULL,
    Comment     VARCHAR(128)   NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (BookingId)  REFERENCES Booking(Id),
    FOREIGN KEY (OptionalId) REFERENCES Optional(Id)
);
