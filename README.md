# ⚖️ PC Comparator

A **full-stack equipment comparison system** built with **ASP.NET 8**, **Next.js 16**, **React 19**, **Entity Framework Core**, **SQL Server**, and **Docker**.

This project demonstrates clean architecture, secure authentication, state management, and production-ready API development.

---

# 📚 Table of Contents

1. Overview
2. Features
3. Tech Stack
4. Architecture Overview
5. Folder Structure
6. Running the Project
   - Option A --- Docker (recommended)
   - Option B --- Manual Setup
7. Default Credentials
8. API Documentation
9. Database
10. Testing
11. Known Limitations and Future Improvements
12. Author

---

# 📝 Overview

**PC Comparator** is an internal platform that allows users to manage, compare, and analyze computer equipment specifications. Users can add equipment, view detailed comparisons based on performance metrics.

Authentication is **JWT-based** with admin and user roles.

---

# ⭐ Features

### 🔐 Authentication & Authorization

- JWT-based authentication
- Roles: Admin, User
- Protected routes and API endpoints

### 💻 Equipment Management

- **CRUD operations** for computer equipment
- Support for multiple units (GB/MB/TB for RAM, GB/TB for storage, Kg/Lb for weight)
- Automatic performance score calculation
- Filter by RAM, storage type, weight
- Pagination support

### ⚖️ Equipment Comparison

- **Side-by-side comparison** of two equipment
- Detailed breakdown by category:
  - RAM capacity
  - Storage capacity and type (HDD/SSD/NVMe)
  - USB ports (2.0, 3.0, USB-C)
  - Weight
  - Power supply
- **Winner determination** based on weighted scoring

### 📊 Smart Scoring System

- Automatic performance scoring (0-100)
- Weighted algorithm considering:
  - 20% RAM
  - 25% Storage (with SSD bonus)
  - 15% USB ports
  - 15% Weight (lighter is better)
  - 25% Power efficiency

### 🎨 Modern UI/UX

- Responsive design (mobile, tablet, desktop)
- Smooth animations and transitions
- Loading states and error handling
- Intuitive comparison interface

### 🗂 Database

- EF Core migrations
- Seed data (10 sample equipment)
- Soft delete support
- Audit timestamps

### ⚙️ API

- RESTful design
- Global exception handling
- FluentValidation
- Caching layer (in-memory)
- Rate limiting
- Swagger documentation

---

# 🧰 Tech Stack

### Backend

- ASP.NET 8
- Entity Framework Core
- SQL Server
- JWT Authentication
- MediatR (CQRS pattern)
- FluentValidation
- Docker

### Frontend

- Next.js 16 (App Router)
- React 19
- TypeScript
- Zustand (state management)
- TanStack Query (server state)
- React Hook Form + Zod
- Tailwind CSS
- shadcn/ui components
- Axios
- Vitest (testing)

---

# 🏛 Architecture Overview

```
                    ┌───────────────────────────┐
                    │         Frontend          │
                    │   Next.js + React 19      │
                    │   Zustand + TanStack      │
                    └─────────────┬─────────────┘
                                  │ HTTP / JSON
                       ┌──────────▼──────────┐
                       │    ASP.NET 8 API     │
                       │  Controllers / JWT   │
                       │   FluentValidation   │
                       └──────────┬──────────┘
                                  │
                       ┌──────────▼──────────┐
                       │ Application Layer    │
                       │ MediatR / Services   │
                       └──────────┬──────────┘
                                  │
                       ┌──────────▼──────────┐
                       │    Domain Layer      │
                       │ Entities / Rules     │
                       └──────────┬──────────┘
                                  │
                       ┌──────────▼──────────┐
                       │ Infrastructure Layer │
                       │  EF Core / Cache     │
                       │     SQL Server       │
                       └──────────────────────┘
```

---

# 📁 Folder Structure

```
pc-comparator/
│
├── backend/
│   ├── PCComparator.API/              # Controllers, Middleware, Configuration
│   ├── PCComparator.Application/      # CQRS Handlers, Services, Validators
│   ├── PCComparator.Domain/           # Entities, Enums, Exceptions
│   └── PCComparator.Infrastructure/   # DbContext, Migrations, Persistence
│
├── frontend/
│   ├── app/                           # Next.js App Router
│   │   ├── (auth)/                    # Login page
│   │   └── (dashboard)/               # Protected pages
│   ├── features/                      # Feature modules
│   │   ├── auth/
│   │   │   ├── components/
│   │   │   ├── hooks/
│   │   │   ├── services/
│   │   │   ├── store/
│   │   │   └── types/
│   │   ├── comparison/
│   │   └── equipment/
│   └── shared/                        # Shared components, hooks, utils
│
└── docker-compose.yml                 # Docker orchestration
```

---

# 🚀 Running the Project

## ✔️ Option A --- Run with Docker (recommended)

```bash
cd thesis-challenge-v2
docker-compose up --build
```

This launches:

- **Frontend**: http://localhost:4321
- **Backend API**: http://localhost:5432/api
- **Swagger**: http://localhost:5432/swagger
- **SQL Server**: localhost:1433

First run takes ~8-10 minutes (downloads images, builds). Subsequent runs: ~30 seconds.

---

## 🧩 Option B --- Run manually (no Docker)

### Backend

```bash
cd backend
dotnet restore
dotnet ef database update --project PCComparator.Infrastructure --startup-project PCComparator.API
cd PCComparator.API
dotnet run
```

### Frontend

```bash
cd frontend
npm install
npm run dev
```

---

# 🔐 Default Credentials

| Username | Password  | Role  |
| -------- | --------- | ----- |
| admin    | Admin123! | Admin |
| user     | User123!  | User  |

---

# 📘 API Documentation

Swagger available at:

```
http://localhost:5432/swagger
```

### Main Endpoints

- `POST /api/v1/auth/login` - Authenticate user
- `GET /api/v1/equipment` - List equipment (paginated, filterable)
- `POST /api/v1/equipment` - Create equipment (Admin only)
- `PUT /api/v1/equipment/{id}` - Update equipment (Admin only)
- `DELETE /api/v1/equipment/{id}` - Delete equipment (Admin only)
- `POST /api/v1/comparison/compare` - Compare two equipment

---

# 🗄 Database

- **Name**: `PCComparatorDB`
- **Migrations**: Automatically applied on startup
- **Seed Data**: 10 sample equipment with varied specs
- **Tables**:
  - Equipment (Id, RAM, Storage, USB, Weight, PSU, Components, Scores)
  - \_\_EFMigrationsHistory

---

# 🔒 Security Features

- JWT token-based authentication
- Role-based authorization (Admin/User)
- CORS configuration
- SQL injection protection (EF Core)
- Input validation (FluentValidation)
- Rate limiting (100 req/min)

---

# 🧪 Testing

### Backend Tests

```bash
cd backend/PCComparator.Tests
dotnet test
```

Includes:

- Domain layer unit tests
- Validator tests
- Handler tests

### Frontend Tests

```bash
cd frontend
npm test
```

Includes:

- Component tests (Vitest + React Testing Library)
- Hook tests
- Store tests
- Schema validation tests

---

# 🐳 Docker Services

| Service        | Description                | Port |
| -------------- | -------------------------- | ---- |
| **backend**    | .NET 8 API                 | 5432 |
| **frontend**   | Next.js 16                 | 4321 |
| **sqlserver**  | SQL Server 2022 Express    | 1433 |
| **migrations** | Database setup (runs once) | N/A  |

---

# 🚧 Known Limitations and Future Improvements

### Current Limitations

- Authentication uses hardcoded users (no registration)
- File uploads not supported (equipment images)
- Comparison limited to 2 items
- No export functionality (PDF, Excel)
- No AI suggestions

### Planned Improvements

- User registration and profile management
- Equipment images upload
- Compare 3+ items simultaneously
- Export comparison results
- Advanced filtering (by brand, price range)
- Equipment history/versioning
- CI/CD pipeline
- Integration tests
- Performance benchmarks
- Admin dashboard analytics
- AI suggestions
- CPU and GPU for scoring

---

# 🔧 Troubleshooting

### Port Conflicts

If ports 4321 or 5432 are in use, edit `docker-compose.yml`:

```yaml
backend:
  ports:
    - "5433:5000" # Change to available port

frontend:
  ports:
    - "4322:3000" # Change to available port
```

---

# 👤 Author

**André Alexander Gil**
**Full-Stack Developer**
Arequipa, Peru

---

# 📄 License

This project was developed as part of a technical challenge.
