# CinemaDesk — Cinema Management Dashboard

An ASP.NET Core MVC cinema management application built with C#, Entity Framework Core and SQLite. The frontend uses Bootstrap and the supplied Falcon v3.24.0 theme assets, with a custom dashboard layout.

## فيديو المشروع
تم إرسال فيديو المشروع لحضرتك عبر الواتساب.


## Run the project

### Visual Studio

1. Extract the ZIP file.
2. Install Visual Studio 2022 with the **ASP.NET and web development** workload and the **.NET 8 SDK**.
3. Open `CinemaAdmin.sln`.
4. Allow NuGet packages to restore, then select the CinemaAdmin launch profile and press **F5** or **Ctrl+F5**.

### Terminal

From the extracted solution folder:

```sh
dotnet restore
dotnet build
dotnet run --project CinemaAdmin/CinemaAdmin.csproj
```

Open **http://localhost:5098**. The first run creates the SQLite database (`cinema.db`) and inserts fictional sample records so the dashboard is immediately usable. Internet access is required for the initial NuGet restore; after restoration, the application's bundled frontend assets work locally.

## Implemented requirements

| Requirement | Implementation |
|---|---|
| Category CRUD | Create, read (list/details), update and delete categories |
| Cinema CRUD | Name, description, address, image upload |
| Actor CRUD | Name, biography/description, image upload |
| Movie CRUD | Name, description, ticket price, status, show date/time, main image, multiple gallery images, category, cinema and multiple actors |
| Home dashboard | Live counts, movie status breakdown, recently added movies and quick actions |
| Client-side validation | Required fields, min/max lengths and price, image count/extension/size, image preview |
| Server-side validation | Data annotations, trimmed required values, duplicate catalog names, valid foreign keys, allowed image extensions and signatures, size limits |
| Alerts | Success and error messages; delete confirmation dialog |
| SOLID principles | Separate controllers, services, repositories, database models, view models and image storage; interface-based dependency injection |

## Database relationships

- **Category 1 → many Movies**
- **Cinema 1 → many Movies**
- **Movie many ↔ many Actors** (through the `MovieActors` join table)
- **Movie 1 → many MovieImages**

Categories, cinemas and actors cannot be deleted while a movie references them. This prevents orphaned or invalid records. Deleting a movie removes its gallery records and stored images.

## Project structure

```text
CinemaAdmin.sln
CinemaAdmin/
├── Controllers/     HTTP requests and MVC navigation
├── Data/            EF Core context, repositories, sample data
├── Models/          Entity models and status enumeration
├── Services/        Business rules, CRUD coordination and image service
├── ViewModels/      Form data, validation attributes and dashboard models
├── Views/           Razor UI (home, movies, categories, cinemas, actors)
├── wwwroot/         Local CSS, JavaScript, Falcon assets and uploaded images
├── Program.cs       Service registration, application configuration
└── appsettings.json
Tests/
└── http_smoke.py    HTTP-level integration smoke checks
```

## SOLID implementation

- **Single Responsibility:** controllers handle HTTP; services implement business rules; repositories handle data access; the image service validates/stores media.
- **Open/Closed:** new repository implementations or image storage implementations can be supplied without changing controllers.
- **Liskov Substitution:** services consume repository and image-storage interfaces without relying on their concrete implementation.
- **Interface Segregation:** separate catalog, movie, dashboard and image-storage contracts keep dependencies specific.
- **Dependency Inversion:** controllers and services receive interface abstractions through ASP.NET Core dependency injection.

## Usage notes

- Default currency: EGP.
- Movie statuses: Upcoming, Now showing and Ended.
- Images: JPG, PNG or WebP, up to 5 MB per image; up to 10 additional images per movie. Images are optional and can be changed or removed.
- Delete operations always use POST requests with anti-forgery protection.
- This is a local educational CRUD dashboard. Authentication, ticket purchasing and production deployment are outside the provided task requirements.

## Testing

The .NET 8 build completed with **0 warnings and 0 errors**. HTTP integration checks verified database seeding, creation, details, updates and deletion for all four catalog entities, image uploads, multi-actor assignments, gallery removal, duplicate and price validation, relational delete protection and movie filtering.

Run the optional test against a separate, disposable database. See `Tests/README.md`.
