# Nuno Movies — CSE 325 Week 02

**Project Report**
This project implements the ASP.NET Core MVC Movie app following the Microsoft Learn tutorial series and extends it to meet the Week 02 additional requirements.

**Completed Requirements**
- Built the MVC app with controllers, views, models, EF Core, and a SQLite database.
- Updated the app title to **Nuno Movies**.
- Seeded the database with at least three favorite movies (four are included).
- Changed the listing page heading from “Index” to **My Movies**.
- Added filtering by **year or newer** in the search options.
- Improved styling by adding padding and visual polish to form inputs.

**Features**
- Full CRUD for movies.
- Search by title, filter by genre, and filter by release year (year or newer).
- Validation for title, genre, rating, and price fields.

**Tech Stack**
- ASP.NET Core MVC
- Entity Framework Core + SQLite
- .NET SDK 10.0

**How to Run**
1. Open a terminal in `W02/NunoMovie`.
2. Restore packages:
   `dotnet restore`
3. Run the app:
   `dotnet run`
4. Open the URL shown in the console (usually `https://localhost:xxxx`).

**Database Notes**
The SQLite database file is `MvcMovie.db` in the project root. If you ever delete it, you can recreate it with:
`dotnet ef database update`
