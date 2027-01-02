# OpsFlow – Enterprise Service Management System

A full-stack Enterprise Service Management application designed to streamline internal IT support operations, manage service requests, and improve ticket resolution workflows through centralized ticket management and role-based access control.

## Overview

OpsFlow enables employees to raise IT support tickets, support managers to assign tickets to engineers, and support engineers to track and resolve assigned issues.

The application provides a centralized platform for managing users, support tickets, ticket activities, and service request progress.

Built using **ASP.NET Core Web API, React, TypeScript, and SQL Server**, the project follows Clean Architecture principles and uses a role-based authorization model.

## Key Features

### Authentication & Authorization
- JWT-based authentication.
- Access token and refresh token management.
- Role-based access control (RBAC).
- Protected frontend routes based on user roles.

### User Management
- View and search application users.
- Create new users.
- Update user information.
- Activate and deactivate user accounts.
- Assign and remove user roles.

### Ticket Management
- Create and manage support tickets.
- Assign tickets to support engineers.
- Filter tickets by status, priority, and category.
- Search tickets and navigate paginated results.
- Update ticket status throughout its lifecycle.

### Ticket Details & Activity Tracking
- View detailed ticket information.
- Add and view ticket comments.
- Track ticket status changes through activity history.
- Display ticket creator, assigned engineer, and activity information.

### My Work
- Support engineers can view tickets assigned to them.
- Access detailed ticket information.
- Update ticket status and communicate through comments.

### Dashboard
- View overall ticket statistics.
- Monitor total, open, assigned, in-progress, resolved, and closed tickets.
- Dashboard statistics available to Admin and Support Manager roles.

## User Roles

| Role | Responsibilities |
|---|---|
| Admin | Manage users, assign roles, and view dashboard statistics. |
| Employee | Create support tickets and track their requests. |
| Support Manager | View and manage tickets, assign engineers, and monitor ticket statistics. |
| Support Engineer | View assigned tickets, update their status, and add comments. |

## Technology Stack

### Frontend
- React
- TypeScript
- Material UI (MUI)
- React Router
- Axios
- Vite

### Backend
- C#
- ASP.NET Core Web API (.NET 10)
- MediatR
- FluentValidation
- Dapper
- BCrypt password hashing
- JWT Authentication

### Database
- Microsoft SQL Server

### Architecture & Development Tools
- Clean Architecture
- Modular Monolith
- CQRS
- Git & GitHub
- Swagger / OpenAPI
- Visual Studio Code

## Architecture

OpsFlow follows Clean Architecture principles with a Modular Monolith approach.

The backend is organized into four projects:

| Project | Responsibility |
|---|---|
| OpsFlow.API | API controllers, authentication, authorization, and middleware. |
| OpsFlow.Application | Application use cases, commands, queries, handlers, DTOs, and validation. |
| OpsFlow.Domain | Domain entities and business rules. |
| OpsFlow.Infrastructure | Dapper repositories, database access, and infrastructure implementations. |

### Request Flow

```text
React Frontend
      |
      v
ASP.NET Core Web API
      |
      v
Controller
      |
      v
MediatR (Commands / Queries)
      |
      v
Application Handlers
      |
      v
Repository Interfaces
      |
      v
Infrastructure (Dapper)
      |
      v
SQL Server
```

## Project Structure

```text
OpsFlow/
│
├── backend/
│   ├── OpsFlow.API/
│   ├── OpsFlow.Application/
│   ├── OpsFlow.Domain/
│   └── OpsFlow.Infrastructure/
│
├── frontend/
│   └── opsflow-client/
│
├── database/
│   └── Scripts/
│
├── docs/
│
└── README.md
```

## Getting Started

### Prerequisites

Make sure the following tools are installed:

- .NET 10 SDK
- Node.js and npm
- Microsoft SQL Server
- Git

### 1. Clone the Repository

```bash
git clone https://github.com/BakthiShetty/OpsFlow.git
cd OpsFlow
```

### 2. Database Setup

1. Start your SQL Server instance.
2. Create a database named `OpsFlowDB`.
3. Execute the SQL scripts available in the `database/Scripts` directory.
4. Configure the database connection string using .NET User Secrets.

Example connection string configuration:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=OpsFlowDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Use the connection string key expected by your application's configuration. Do not commit actual database credentials or secrets to source control.

### 3. Run the Backend

Navigate to the backend API project:

```bash
cd backend/OpsFlow.API
```

Configure the required application secrets and settings, then run:

```bash
dotnet restore
dotnet run
```

The API will be available at the configured launch URL.

Swagger documentation can be accessed through the API's Swagger endpoint when enabled.

### 4. Run the Frontend

Open another terminal and navigate to:

```bash
cd frontend/opsflow-client
```

Install dependencies:

```bash
npm install
```

Configure the frontend API base URL in a local `.env` file:

```env
VITE_API_BASE_URL=http://localhost:5184/api
```

Start the development server:

```bash
npm run dev
```

Open the local URL displayed by Vite in your browser.

## API Capabilities

The backend exposes RESTful endpoints for the following modules:

| Module | Capabilities |
|---|---|
| Authentication | Login, token refresh, logout |
| Users | Create, retrieve, update, deactivate, and manage roles |
| Roles | Retrieve available roles |
| Tickets | Create, retrieve, update, assign, and filter tickets |
| Ticket Comments | Add and retrieve comments |
| Ticket History | Retrieve ticket activity history |
| Dashboard | Retrieve ticket statistics |

API endpoints are documented using Swagger / OpenAPI.

## Security

- JWT-based authentication.
- Refresh token management.
- Role-based endpoint authorization.
- Password hashing using BCrypt.
- Protected frontend routes.
- Database access through parameterized Dapper queries.
- Sensitive configuration maintained outside source control.

## Future Enhancements

- Real-time ticket notifications using SignalR.
- Background job processing using Hangfire.
- Automated unit and integration testing.
- Cloud deployment and production monitoring.

## Author

**Bakthi Shetty**

Software Developer | .NET | React | Full-Stack Development

[GitHub Profile](https://github.com/BakthiShetty)

---

*Built to demonstrate full-stack application development, backend architecture, database integration, authentication, and enterprise workflow management.*
