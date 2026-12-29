-- HamSafar APP: database and tables (run once in SSMS)
IF DB_ID('HamSafarDB') IS NULL
    CREATE DATABASE HamSafarDB;
GO
USE HamSafarDB;
GO

CREATE TABLE Users (
    UserId    INT IDENTITY(1,1) PRIMARY KEY,
    Name      NVARCHAR(100) NOT NULL,
    Email     NVARCHAR(150) NOT NULL UNIQUE,
    Phone     NVARCHAR(20)  NOT NULL,
    Password  NVARCHAR(100) NOT NULL,
    Role      NVARCHAR(20)  NOT NULL DEFAULT 'Customer'
              CHECK (Role IN ('Customer', 'Admin'))
);

CREATE TABLE Vehicles (
    VehicleId  INT IDENTITY(1,1) PRIMARY KEY,
    Type       NVARCHAR(20)  NOT NULL CHECK (Type IN ('Car', 'Bike')),
    Model      NVARCHAR(100) NOT NULL,
    Color      NVARCHAR(50)  NOT NULL,
    LicenseNo  NVARCHAR(30)  NOT NULL UNIQUE,
    FarePerKm  DECIMAL(10,2) NOT NULL CHECK (FarePerKm > 0),
    Status     NVARCHAR(20)  NOT NULL DEFAULT 'Available'
               CHECK (Status IN ('Available', 'Booked', 'Removed'))
);

CREATE TABLE Locations (
    LocationId  INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Roads (
    RoadId          INT IDENTITY(1,1) PRIMARY KEY,
    FromLocationId  INT NOT NULL REFERENCES Locations(LocationId),
    ToLocationId    INT NOT NULL REFERENCES Locations(LocationId),
    DistanceKm      DECIMAL(8,2) NOT NULL CHECK (DistanceKm > 0),
    CHECK (FromLocationId <> ToLocationId),
    UNIQUE (FromLocationId, ToLocationId)
);

CREATE TABLE Rides (
    RideId         INT IDENTITY(1,1) PRIMARY KEY,
    UserId         INT NOT NULL REFERENCES Users(UserId),
    VehicleId      INT NOT NULL REFERENCES Vehicles(VehicleId),
    PickupId       INT NOT NULL REFERENCES Locations(LocationId),
    DestinationId  INT NOT NULL REFERENCES Locations(LocationId),
    DistanceKm     DECIMAL(8,2)  NOT NULL CHECK (DistanceKm > 0),
    Fare           DECIMAL(10,2) NOT NULL CHECK (Fare >= 0),
    BookedAt       DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    Status         NVARCHAR(20)  NOT NULL DEFAULT 'Booked'
                   CHECK (Status IN ('Booked', 'Completed', 'Cancelled')),
    CHECK (PickupId <> DestinationId)
);
GO

-- A vehicle can have only one active ride at a time
CREATE UNIQUE INDEX UX_Rides_ActiveVehicle
    ON Rides(VehicleId) WHERE Status = 'Booked';
GO