NextVibe - Music Discovery & Artist Explorer

How to run the application correctly:
Once you open the project in Visual Studio, run "Update-Database" in the Package Manager Console (or "dotnet ef database update --project NextVibe.csproj"). This creates the database and applies all EF Core migrations. Seed data is inserted automatically when the application starts.

If artists, albums, tracks or roles do not appear correctly, reset the database:
Drop-Database
Update-Database

Administrator Account Setup:
The administrator account (admin@nextvibe.com) is created automatically on first run.
The password is NOT stored in the source code. You must configure it via .NET User Secrets before running the application.

To set the admin password locally using .NET User Secrets:

  dotnet user-secrets set "AdminSettings:Password" "YourChosenPassword" --project NextVibe.csproj

Replace "YourChosenPassword" with a password of at least 6 characters.

If the AdminSettings:Password secret is not set, the administrator account will not be created automatically on first run.

For non-development environments (e.g., production), set the following environment variable instead:
  AdminSettings__Password=YourChosenPassword

Roles and Access:
As a guest you can access the homepage, explore, genres, moods, albums and games sections of the website.
A registered user has My Vibes, Recommendations and Profile sections added, while an admin has access to the Admin Panel and full entity management.

Discographies and Recommendations:
Artists such as Kanye West, Sabrina Carpenter, Metallica, Nirvana, Kendrick Lamar, Don Toliver and Ken Carson include discographies and tracklists on their details pages.
In order to test recommendations, add an artist whose genre is shared by two or more artists (for example, adding Sabrina Carpenter to My Vibes recommends The Weeknd).
The search and explore filters use AJAX to return partial views for filtering by name, genre and mood.

Main Implemented Functionalities:
- Authentication with login and register (ASP.NET Core Identity)
- Authorization with user roles and role-based access restrictions
- Artist, genre, mood and album browsing
- Artist details with discography and album details with tracklists
- Favorites system through My Vibes (heart toggle persisted in SQL Server)
- Recommendation system based on favorite artist genres
- Music mini-games (Guess the Song, Guess the Album with color palette hints, Finish the Lyric, Daily Challenge and Leaderboard)
- Admin panel with entity management and CRUD operations for artists, genres, moods, albums, tracks and users
- Search and filtering functionality

Technologies and Frameworks:
- ASP.NET Core MVC (.NET 10)
- C#
- Entity Framework Core (SQL Server provider)
- SQL Server
- ASP.NET Core Identity
- Razor Views, HTML and CSS
- Bootstrap 5
- SkiaSharp (cross-platform image processing, MIT License)

Development Tools:
- Visual Studio 2026
- SQL Server Management Studio 21
- Git and GitHub
- xUnit
- Serilog
- GitHub Actions

Database:
- Managed with EF Core Code-First migrations (including AddUniqueIndexesForArtistMoodsAndFavorites).
- Core entities: Artists, Genres, Moods, ArtistMoods, ArtistAlbums, AlbumTracks, UserFavoriteArtists, ApplicationUsers, GameScores, LyricChallenges, GameAchievements and UserAchievements.
- Foreign keys enforce relationships between artists, genres, moods, albums, tracks, favorites and game records.
- Unique composite indexes prevent duplicate records at the database level on ArtistMoods (ArtistId, MoodId) and UserFavoriteArtists (UserId, ArtistId).

Logging:
- Configured with Serilog in Program.cs and appsettings.json.
- Outputs to both Console and daily rolling log files in the Logs/ directory (Logs/nextvibe-.log) with 14-day retention.
- Includes HTTP request logging via Serilog.AspNetCore without logging passwords or authentication tokens.

Testing:
- Separate xUnit test project (NextVibe.Tests) targeting .NET 10 with 14 automated unit tests:
  - RecommendationServiceTests
  - UserFavoriteArtistServiceTests
  - ColorPaletteServiceTests
- Tests run in Release configuration without requiring SQL Server or application secrets.

CI/CD:
- GitHub Actions workflow (.github/workflows/ci.yml) triggered on push and pull_request to main.
- Runs on ubuntu-latest with .NET 10 SDK: restores dependencies, builds NextVibe.slnx in Release configuration, and executes all xUnit tests in Release configuration.

Image processing: SkiaSharp (MIT License)
