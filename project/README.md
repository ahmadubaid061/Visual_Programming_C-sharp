# HamSafar

A desktop ride booking app for Islamabad and Rawalpindi, built with C# Windows Forms (.NET Framework) and Microsoft SQL Server.

**Author:** Ubaid Ahmad (Roll No. 2410-0011)
**Course:** Visual Programming

## Features

**Customer**
- Register, log in and update profile
- Search available cars and bikes
- See distance and fare, then book a ride
- View ride history, and complete or cancel a booked ride

**Admin**
- View, add, update and remove vehicles

## Requirements

- Windows
- Visual Studio with the .NET desktop development workload
- SQL Server LocalDB
- SQL Server Management Studio (SSMS)

## Setup

1. In SSMS, connect to `(localdb)\MSSQLLocalDB`.
2. Run `HamSafar_database.sql`, then `HamSafar_locations.sql`.
3. Create an admin account, choosing your own password:

   ```sql
   USE HamSafarDB;
   INSERT INTO Users (Name, Email, Phone, Password, Role)
   VALUES (N'Admin', N'admin@hamsafar.com', N'03000000000', N'choose-a-password', 'Admin');
   ```

4. Open the solution in Visual Studio and press **F5**.

If you use a different SQL Server, change the connection string in `Classes/Database.cs`.

## How to use

1. Log in as admin and add some vehicles.
2. Log out, register a customer account and log in.
3. Choose **Book Ride**, select pickup, destination and vehicle type, then **Search**.
4. Click a vehicle to see the fare, then **Confirm**.
5. Open **View History** to complete or cancel the ride.

## Project structure

```
HamSafar/
├── Forms/          login, register, dashboard, book ride,
│                   ride history, profile, manage vehicles
├── Classes/
│   ├── Database.cs    connection, queries, session
│   ├── Vehicle.cs     enums, IVehicle, Vehicle, Car, Bike
│   ├── CityGraph.cs   shortest distance (Dijkstra)
│   └── CityData.cs    roads and distances
└── Program.cs
```

## Concepts used

OOP (interface, abstract class, inheritance, polymorphism, encapsulation), enums, dictionaries, graphs, Dijkstra's algorithm, event-driven programming, ADO.NET, parameterized queries, transactions and exception handling.

## Fare calculation

`Fare = shortest distance (km) × vehicle fare per km`

## Limitations

- Road distances are estimates based on map positions.
- Passwords are stored as plain text, so use made-up passwords only.
- No online payments, driver accounts or live maps.