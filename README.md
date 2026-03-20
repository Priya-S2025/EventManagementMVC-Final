# Event Management MVC Application

This is a simple ASP.NET Core MVC web application for managing community events. It demonstrates the MVC architecture with:

- **Model:** `Event` and `LoginViewModel`
- **View:** Razor views for login, event list, add event, and edit event
- **Controller:** `AccountController` and `EventsController`
- **Database:** SQLite (`events.db`) for persistent event storage
- **Authentication:** Cookie-based login/logout with a seeded demo user

## Features

- Login and logout
- Add event
- View all events
- Edit event
- Delete event
- Input validation
- Persistent SQLite database

## Default Login

- Username: `admin`
- Password: `Admin@123`

## How to Run Locally

1. Open the project folder in Visual Studio 2022 or VS Code.
2. Restore packages:
   ```bash
   dotnet restore
   ```
3. Run the application:
   ```bash
   dotnet run
   ```
4. Open the localhost URL shown in the terminal.

## Recommended NuGet Packages

These are already included in the `.csproj` file:

- `Microsoft.EntityFrameworkCore.Sqlite`
- `Microsoft.EntityFrameworkCore.Design`
- `Microsoft.AspNetCore.Authentication.Cookies`

## Deployment Note

GitHub Pages is for **static** HTML/CSS/JavaScript sites, so it is **not suitable** for a server-side ASP.NET Core MVC app. For a live deployment, use a host that supports ASP.NET Core, such as **Azure App Service** or **IIS**.

## Suggested Video Presentation Flow

1. Show the login page.
2. Log in with the demo credentials.
3. Show the event list.
4. Add a new event.
5. Edit the event.
6. Delete the event.
7. Briefly explain MVC folders: Models, Views, Controllers, Data.
8. Mention SQLite persistence and cookie-based authentication.
