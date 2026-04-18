# Kias Kar Kompany - ICE Task 02

An ASP.NET Core MVC application for managing vehicles and manufacturers.

## Features

- Full CRUD for Vehicles
- Full CRUD for Manufacturers
- SQL Server LocalDB connection via `appsettings.json`
- MVC routing configured in `Program.cs`

## Setup

1. Open the solution in Visual Studio or VS Code.
2. Restore NuGet packages.
3. Ensure SQL Server LocalDB is available.
4. Update the connection string in `appsettings.json` if needed.
5. Run the project and browse to the local host URL.

## Database

The application uses Entity Framework Core with the following connection string key:

`Kias_Kar_KompanyContext`

## Main Routes

- `/` or `/Home/Index`
- `/Vehicles`
- `/Manufacturers`
- `/Dealerships`

## Notes

- The app is built as an MVC project.
- Vehicle images are displayed from the `VehicleImageURL` field.
- The project is ready for commit to Git after placing these files into the repository.
