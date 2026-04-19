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

## Screenshots

<img width="1919" height="948" alt="Screenshot 2026-04-19 102947" src="https://github.com/user-attachments/assets/2f3d26b4-9f77-4c46-85dc-0f93cbf8e2dd" />
<img width="1919" height="948" alt="Screenshot 2026-04-19 102959" src="https://github.com/user-attachments/assets/e4bdf875-b391-4fb2-b9d0-06642e261f9c" />
<img width="1919" height="944" alt="Screenshot 2026-04-19 103326" src="https://github.com/user-attachments/assets/16a5ac70-ecb1-4c09-86fa-7e3ae0f98418" />


## Notes

- The app is built as an MVC project.
- Vehicle images are displayed from the `VehicleImageURL` field.
- The project is ready for commit to Git after placing these files into the repository.
