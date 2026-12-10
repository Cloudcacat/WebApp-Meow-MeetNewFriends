# 🐾 Meow – Meet New Friends

A social platform for discovering and organizing group activities. Create an event, set your requirements, and let people join — or browse activities others have posted and meet someone new.

---

## Features

- **Activity Feed** – Browse open activities filtered by category, sorted by date or relevance. If you're logged in, results match your interests automatically.
- **Create Activities** – Post an activity with a name, category, date/time, location, participant cap, minimum age, cover image, and optional screening questions.
- **Join & Leave** – Join activities with a single click. If the creator added screening questions, you answer them before joining. Age is checked automatically against the activity's minimum age requirement.
- **Participant Management** – Creators can manually approve or reject applicants, or set the activity to auto-approve and auto-close once the cap is reached.
- **Comments & Replies** – Each activity has a comment section with threaded replies and `@mention` support.
- **Notifications** – In-app notifications for joins, approvals, rejections, comments, replies, and when an activity fills up.
- **User Profiles** – Register with a username/password or sign in with Google. Set your profile photo, birthday, gender, and interests.
- **Search** – Full-text search across activity names and descriptions.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Database | PostgreSQL (via Entity Framework Core + Npgsql) |
| Auth | ASP.NET Core Identity + Google OAuth 2.0 |
| File Storage | AWS S3 |
| Background Jobs | .NET `IHostedService` (activity notifications) |
| Config / Secrets | Environment variables loaded via `DotNetEnv` |

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL instance (local or cloud)
- AWS S3 bucket
- Google OAuth credentials (Client ID + Secret)

---

## Getting Started

### 1. Clone the repository

```bash
git clone <repo-url>
cd WebApp-Meow-MeetNewFriends
```

### 2. Create a `.env` file

Create a `.env` file in the project root (this file is gitignored):

```env
ConnectionStrings__DefaultConnection=Host=localhost;Database=meow_db;Username=postgres;Password=yourpassword

Google_ClientId=your-google-client-id
Google_ClientSecret=your-google-client-secret

AWS_ACCESS_KEY_ID=your-aws-access-key
AWS_SECRET_ACCESS_KEY=your-aws-secret-key
AWS_REGION=your-region
AWS_BUCKET_NAME=your-bucket-name
```

### 3. Apply database migrations

```bash
dotnet ef database update
```

### 4. Run the app

```bash
dotnet run
```

The app will be available at `https://localhost:5001` (or the port shown in the terminal).

---

## Project Structure

```
Controllers/
  Account/        # Registration, login, Google OAuth, profile image upload
  Activity/       # Activity detail, join/leave, create/edit, cover image
  Comment/        # Comments and replies with @mention
  Notification/   # In-app notification feed and read/unread management
  Participant/    # Creator's view: approve and reject applicants

Models/
  Activity/       # Activity entity
  ApplicationUser/ # Extended IdentityUser (name, birthday, interests, etc.)
  Comment/        # Comment and Reply entities
  Notification/   # Notification entity
  Participant/    # Participant entity (links users to activities)
  ViewModels/     # View-specific models for each feature area

Data/
  ApplicationDbContext.cs   # EF Core context with all table definitions
  Migrations/               # EF migration history
```

---

## Environment Notes

- Cookies are configured with `SameSite=None` and `Secure=Always` for compatibility with cross-origin setups and OAuth redirects.
- Profile pictures and activity cover images are stored in AWS S3, not on disk.
- The `.env` file is loaded at startup via `DotNetEnv` — do not commit it.

---

## License

This project is for educational purposes.
