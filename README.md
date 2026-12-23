# MonthlyReport

A full-stack web application for tracking, managing, and exporting monthly work reports with comprehensive authentication and multiple export formats.

---

## Live Application

**https://monthlyreport.paweldywan.com/**

---

## Overview

MonthlyReport is a modern web application built with .NET 11 and React that enables users to track their work hours, manage time entries, and export reports in various formats. The application features user authentication, data persistence with PostgreSQL, and flexible export capabilities.

## Key Features

- **User Authentication**: Secure user registration, login, and account management with ASP.NET Core Identity
- **Time Entry Management**: Create, read, update, and delete work time entries
- **Multiple Export Formats**: Export reports in XLSX, XLS, CSV, PDF, HTML, JSON, XML, and TXT formats
- **Data Filtering & Sorting**: Advanced filtering and sorting capabilities for time entries
- **Responsive UI**: Modern React-based frontend with Material UI
- **RESTful API**: Clean API design with Swagger documentation
- **Database Migrations**: Entity Framework Core with PostgreSQL support

## Architecture

The solution follows a clean, layered architecture:

```
MonthlyReport/
|
+-- MonthlyReport.Server/       # ASP.NET Core Web API + Razor Pages
|   +-- Controllers/            # API endpoints (Entry, Export, Account)
|   +-- Areas/Identity/         # Authentication pages
|   +-- Services/               # Template services
|   +-- Views/Templates/        # Razor templates for exports
|
+-- MonthlyReport.BLL/          # Business Logic Layer
|   +-- Services/               # Business services (Entry, Export, HtmlToPdf)
|   +-- Interfaces/             # Service contracts
|   +-- Models/                 # DTOs and view models
|   +-- Enums/                  # Export types, sort direction
|   +-- Extensions/             # Helper extensions
|
+-- MonthlyReport.DAL/          # Data Access Layer
|   +-- Entities/               # EF Core entities
|   +-- Migrations/             # Database migrations
|   +-- MonthlyReportContext.cs # DbContext
|   +-- MonthlyReportSeeder.cs  # Database seeding
|
+-- monthlyreport.client/       # React + TypeScript Frontend
    +-- src/                    # React components and logic
    +-- package.json            # Node dependencies
```

## Getting Started

### Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)
- [Node.js](https://nodejs.org/) 20.19 or later on Node 20, 22.13 or later on Node 22, or Node 24+; and npm
- [PostgreSQL](https://www.postgresql.org/download/)

### Local Git Hooks

From the repository root, install Husky to enable the pre-commit checks:

```bash
npm install
npm --prefix monthlyreport.client install
```

Before each commit, the hook runs frontend lint and build, verifies .NET formatting, and runs the .NET tests. GitHub Actions remains the authoritative check.

### Continuous Integration

The [CI workflow](./.github/workflows/ci.yml) runs on every push and pull request. It reports three checks:

- **build** — builds the .NET solution and frontend
- **test** — runs .NET tests and the frontend test script, if one is configured
- **lint** — verifies .NET formatting and runs frontend ESLint

Configure branch protection in GitHub repository settings if these checks should be required before merging.

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/dev/MonthlyReport.git
   cd MonthlyReport
   ```

2. **Configure the database**
   
   Update the connection string in `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=MonthlyReport;Username=your_user;Password=your_password"
     }
   }
   ```

3. **Restore and build the backend**
   ```bash
   dotnet restore
   dotnet build
   ```

4. **Apply database migrations**
   ```bash
   dotnet ef database update --project MonthlyReport.DAL --startup-project MonthlyReport.Server
   ```

5. **Install frontend dependencies**
   ```bash
   cd monthlyreport.client
   npm install
   ```

### Running the Application

#### Development Mode

**Option 1: Run both together (recommended)**
```bash
# From the solution root
dotnet run --project MonthlyReport.Server
```
This starts both the backend (https://localhost:7118) and frontend (https://localhost:5173) via SPA proxy. Startup applies pending database migrations. Sample accounts and entries are disabled by default; to seed them locally, set `SeedSampleData` to `true` and configure `SeedUser:Email` and `SeedUser:Password` with development user secrets or environment variables. Sample seeding runs only in the Development environment.

**Option 2: Run separately**

Backend:
```bash
dotnet run --project MonthlyReport.Server
```

Frontend (in a separate terminal):
```bash
cd monthlyreport.client
npm run dev
```

#### Production Build

```bash
# Build frontend
cd monthlyreport.client
npm run build

# Run server
cd ..
dotnet run --project MonthlyReport.Server --configuration Release
```

## Technology Stack

### Backend
- **.NET 11** - Web framework
- **ASP.NET Core Identity** - Authentication & authorization
- **Entity Framework Core 11** - ORM
- **PostgreSQL** - Database
- **Npgsql** - PostgreSQL provider
- **Puppeteer Sharp** - PDF generation
- **NPOI** - Excel file generation
- **CsvHelper** - CSV processing
- **Swashbuckle** - API documentation

### Frontend
- **React 19** - UI framework
- **TypeScript 6** - Type safety
- **Vite 8** - Build tool
- **Material UI 9 and Emotion** - UI components and styling
- **Font Awesome** - Icons
- **date-fns and Moment.js** - Date handling

## API Documentation

When running in development mode, access the Swagger UI at:
```
https://localhost:7118/swagger
```

### Main Endpoints

- **Entry Management**
  - `GET /api/entry` - Get entries, with optional query filters and `sort.property` / `sort.direction`
  - `POST /api/entry` - Create new entry
  - `PUT /api/entry` - Update the entry identified by the request body's `id`
  - `DELETE /api/entry/{id}` - Delete entry

- **Export**
  - `POST /api/export` - Export entries in various formats (XLSX, CSV, PDF, etc.)

- **Account**
  - Identity endpoints for authentication and account management

## Database Schema

**Entry Table**
- `Id` - Primary key
- `DateFrom` - Start date/time
- `DateTo` - End date/time
- `Hours` - Calculated hours
- `UserId` - Foreign key to AspNetUsers
- Additional fields for work description, project, etc.

## Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Author

**Pawel Dywan**
- Website: [paweldywan.com](https://paweldywan.com/)
- GitHub: [@paweldywan](https://github.com/paweldywan)

## Acknowledgments

- Built with ASP.NET Core and React
- Uses modern .NET 11 features
- Razor Pages for server-side rendering
- Clean architecture principles

