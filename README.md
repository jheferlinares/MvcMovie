# Jhefersson Linares Movies - ASP.NET Core MVC Application

## W02 Assignment: ASP.NET Core UI: MVC

### Overview
This is a complete ASP.NET Core MVC web application for managing a movie database, created as part of the W02 assignment.

### Features Implemented
- ✅ **Personalized Title**: "Jhefersson Linares Movies"
- ✅ **Movie Management**: Full CRUD operations (Create, Read, Update, Delete)
- ✅ **Database**: SQLite with Entity Framework Core
- ✅ **Search & Filter**: Search by title, filter by genre, filter by year or newer
- ✅ **Validation**: Data validation on all forms
- ✅ **Improved Styling**: Padding added to all form elements
- ✅ **8 Sample Movies**: Pre-loaded with popular movies

### Requirements Completed
1. **Changed title** from "Movie App" to "Jhefersson Linares Movies"
2. **Added 8 movies** (more than the required 3)
3. **Changed listing title** from "Index" to "My Movies"
4. **Added year filter** to display movies from selected year or newer
5. **Improved styling** with padding on all form input elements
6. **Complete tutorial implementation** following Microsoft's ASP.NET Core MVC tutorial

### Technologies Used
- ASP.NET Core MVC
- Entity Framework Core
- SQLite Database
- Bootstrap 5
- jQuery
- Razor Views

### How to Run
1. Clone the repository
2. Navigate to the project folder
3. Run `dotnet restore`
4. Run `dotnet run`
5. Open browser to `https://localhost:5001` or `http://localhost:5000`

### Project Structure
```
Controllers/     # MVC Controllers (HomeController, MoviesController)
Models/          # Data Models (Movie, MovieGenreViewModel, ErrorViewModel)
Views/           # Razor Views
Data/            # Database Context and Initializer
Migrations/      # Entity Framework Migrations
wwwroot/         # Static files (CSS, JS, libraries)
```

### Screenshots
- Home Page with personalized title
- Movies listing with search filters
- Create/Edit forms with validation
- Details and Delete views

### Author
Jhefersson Linares

### Assignment Details
W02 Assignment: ASP.NET Core UI: MVC
Complete implementation of Microsoft's ASP.NET Core MVC tutorial with additional required functionality.