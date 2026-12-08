# DetailingStudio

### Automotive detailing studio management system

**Customers. Vehicles. Orders. Pricing. Business analytics.**

A centralized, role-based web application built with ASP.NET Core MVC to manage the daily operations of an automotive detailing studio.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C Sharp](https://img.shields.io/badge/C%23-ASP.NET%20Core%20MVC-239120?style=for-the-badge)
![EF Core](https://img.shields.io/badge/EF%20Core-10.0.15-6842B9?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927?style=for-the-badge)

![NUnit](https://img.shields.io/badge/Tests-NUnit-2E7D32?style=flat-square)
![Line coverage](https://img.shields.io/badge/Line%20coverage-99.9%25-brightgreen?style=flat-square)
![Branch coverage](https://img.shields.io/badge/Branch%20coverage-91.4%25-brightgreen?style=flat-square)
![Architecture](https://img.shields.io/badge/Architecture-Multi--layered-2563EB?style=flat-square)

**SoftUni · ASP.NET Core Fundamentals & Advanced · 2026**

[Features](#features) · [Architecture](#architecture) · [Database](#database-design) · [Installation](#installation-and-setup) · [Testing](#testing-and-code-coverage) · [AI Usage](#ai-usage)

---

## Project overview

DetailingStudio was inspired by the practical needs of an automotive detailing business. Instead of managing appointments, customer records, vehicle information, price lists and expenses separately, the application brings them together into a single internal management system.

Originally developed during the ASP.NET Core Fundamentals course, the project was extended for ASP.NET Core Advanced with a multi-project architecture, repository and service layers, ASP.NET Core Identity, role-based authorization, administrative areas, server-side pagination, error handling and automated service tests.

| Application at a glance | |
| :--- | :--- |
| Business modules | 6 |
| Domain entities | 9, excluding Identity entities |
| Projects in the solution | 8, including the test project |
| Business service classes | 6 |
| Operational roles | Administrator and Employee |
| Test cases defined in the suite | 165 |
| Service-layer line coverage | **99.9%** |
| Service-layer branch coverage | **91.4%** |

## Features

### Home and navigation

- A role-aware landing page with module cards and quick actions.
- Direct access to customers, vehicles, orders and services for authorized staff.
- Dedicated Dashboard and Expenses cards for administrators.
- Shared navigation, responsive Bootstrap layout and light/dark theme support.

### Customer management

Create, view and edit customer records, including names, telephone numbers and optional email addresses. A customer can own multiple vehicles. Administrators can delete customers only when the operation does not violate the vehicle relationship rules.

The customer listing supports server-side search by first name, last name, full name, phone number and email, with paginated results.

### Vehicle management

Maintain vehicle information and associate it with an existing or newly created customer.

| Vehicle information | |
| :--- | :--- |
| Identification | Make, model, registration number and VIN |
| Additional details | Year and color |
| Business information | Vehicle category and owner |

- Search by make, model, registration number, VIN, owner, phone or category.
- Reuse an existing customer by phone number when adding an owner through the supported creation workflow.
- Prevent deletion of vehicles that already have associated orders.
- Paginate the vehicle listing on the server.

### Service catalog and category-based pricing

Services are classified as **Main** or **Additional** and can have individual prices for different vehicle categories.

The default vehicle categories are Small, Medium, Large, SUV and Van.

#### Example price matrix

The following prices are illustrative, not the application's seeded price list.

| Vehicle category | One-step polishing |
| :--- | ---: |
| Small | €100.00 |
| Medium | €120.00 |
| Large | €140.00 |
| SUV | €160.00 |
| Van | €180.00 |

Administrators can create and update services and their prices. The application validates service types, category assignments and prices. Services that are already referenced by historical orders are deactivated instead of being deleted. Inactive services are excluded from new orders.

### Order and appointment management

An order connects a vehicle, its owner, one or more services, an appointment and the corresponding prices.

- Choose an existing vehicle or register a new one directly from the order form.
- Select an existing customer or enter a new customer's information.
- Choose multiple available services and preview the total price for the selected vehicle category.
- Set the appointment date and time and add notes.
- Search orders by vehicle, registration number or customer details; filter by status and browse paginated results.
- Update appointment details and status while retaining historical service prices.

| Supported status | Meaning |
| :--- | :--- |
| `Pending` | Order created and awaiting work |
| `In Progress` | Work is underway |
| `Completed` | Work has been completed |
| `Cancelled` | Order has been cancelled |

These are supported status values, not an enforced one-way state machine. Historical orders remain available; order deletion is not part of the current application workflow.

### Expense tracking

The administrative expense module provides CRUD operations for expenses, including description, amount, date, category and optional notes.

Default expense categories: **Consumables**, **Rent**, **Utilities**, **Equipment**, **Marketing** and **Other**.

Expenses are validated on the server and used in monthly business calculations.

### Financial dashboard

The administrator-only dashboard provides an overview of business activity:

| Metric | Description |
| :--- | :--- |
| Completed orders | Number of completed orders scheduled within the current month |
| Services performed | Number of service entries in those orders |
| Revenue | Sum of historical prices in eligible completed orders |
| Expenses | Sum of expenses dated within the current month |
| Profit | Monthly revenue minus monthly expenses |
| Customers | Total number of customer records |
| Recent activity | Five most recently created orders |

Interactive Chart.js visualizations show daily revenue versus expenses and the distribution of completed services. Chart colors adapt to the selected theme.

> **Accounting convention:** monthly order revenue is attributed to the order's `AppointmentDate` when its status is `Completed`. It is not a payment ledger and does not currently record a separate completion or payment date.

### Search, filtering and pagination

| Module | Search / filter criteria | Page size |
| :--- | :--- | ---: |
| Customers | Name, full name, phone, email | 10 |
| Vehicles | Make, model, registration, VIN, owner, phone, category | 10 |
| Orders | Vehicle and customer details, order status | 10 |
| Services | Vehicle category | — |

Filtering is applied before pagination, with EF Core queries, `CountAsync`, deterministic ordering and `Skip` / `Take`. Out-of-range page numbers are normalized by the service layer.

### User interface

The application uses responsive Razor views, shared layouts and partial views, Bootstrap components, custom CSS and JavaScript. Theme preference is stored in browser `localStorage` and restored across page loads; when no preference has been set, the system color scheme is used.

---

## Business workflows

### Creating an order

![Order creation workflow](docs/images/order-workflow.png)

[Mermaid source](docs/order-workflow.mmd)

### Historical pricing and financial calculations

When an order is created, prices are obtained from the database, not trusted from the browser. The selected values are stored in the `DetailingOrderService` entries. Later changes to the service catalog do not overwrite existing order prices.

![Historical pricing and monthly profit](docs/images/financial-workflow.png)

[Mermaid source](docs/financial-workflow.mmd)

Other business rules include valid foreign-key selections, duplicate service selection normalization, server-side amount and price validation, and protection of records that are required for historical data integrity.

---

## Authentication and authorization

The application uses the standard ASP.NET Core Identity system with `IdentityUser`, `IdentityRole` and cookie authentication. It is an internal staff application rather than a public customer portal.

| Capability | Employee | Administrator |
| :--- | :---: | :---: |
| Sign in and access Home | Yes | Yes |
| View, create and edit customers | Yes | Yes |
| Delete eligible customers | No | Yes |
| View, create and edit vehicles | Yes | Yes |
| Delete eligible vehicles | No | Yes |
| View, create and update orders | Yes | Yes |
| Browse service catalog and prices | Yes | Yes |
| Manage services and prices | No | Yes |
| Access financial dashboard | No | Yes |
| Manage expenses | No | Yes |

The `User` role is also seeded and assigned to seeded staff accounts. Business endpoints require `Administrator` or `Employee`; the `User` role alone does not grant application access.

- Default and fallback authorization policies protect business endpoints.
- The `Administration` MVC area uses an administrator-only base controller.
- Public self-registration is disabled. Initial staff accounts are provisioned through `IdentitySeeder` using configuration rather than committed passwords.
- The seeded accounts have confirmed email addresses, allowing them to sign in without a configured email provider.
- Hiding UI actions is a usability feature; authorization checks are performed on the server.

### Main routes

| Route | Access |
| :--- | :--- |
| `/` or `/Home/Index` | Staff |
| `/Customers` | Staff |
| `/Vehicles` | Staff |
| `/DetailingOrders` | Staff |
| `/Services` | Staff (management actions restricted) |
| `/Administration/Dashboard` | Administrator |
| `/Administration/Expenses` | Administrator |
| `/Identity/Account/Login` | Anonymous access allowed |
| `/Error/{statusCode}` | Anonymous access allowed |

---

## Architecture

DetailingStudio follows a multi-layered ASP.NET Core MVC architecture. Controllers coordinate requests, services implement business rules, and the repository layer provides access to EF Core data. Interfaces and dependency injection allow services to be tested independently of the web application.

![Multi-layered application architecture](docs/images/architecture.png)

[Mermaid source](docs/architecture.mmd)

### Solution structure

```text
DetailingStudio.slnx
├── DetailingStudio/                  # MVC web application
│   ├── Areas/
│   │   ├── Administration/          # Dashboard and Expenses
│   │   └── Identity/                # Identity UI overrides
│   ├── Controllers/
│   ├── Infrastructure/Seeding/
│   ├── Views/
│   ├── wwwroot/
│   └── Program.cs
├── DetailingStudio.Data/             # DbContext, configurations, migrations, repository
├── DetailingStudio.Data.Common/      # IRepository<T> abstraction
├── DetailingStudio.Data.Models/      # Domain entities and enums
├── DetailingStudio.GCommon/          # Validation and role constants
├── DetailingStudio.Services.Core/    # Business logic, interfaces and operation results
├── DetailingStudio.Web.ViewModels/   # Form, query and display models
└── DetailingStudio.Services.Tests/   # NUnit tests and test database helper
```

### Service layer

| Service | Responsibility |
| :--- | :--- |
| `CustomerService` | Customer management, search and deletion rules |
| `VehicleService` | Vehicle management, owner resolution and category validation |
| `ServiceService` | Service catalog, price management and deactivation |
| `OrderService` | Order creation, validation, status updates and price snapshots |
| `ExpenseService` | Expense CRUD, amount validation and categories |
| `DashboardService` | Revenue, expenses, profit and service statistics |

### Design principles

- Separation of concerns between presentation, business logic and data access.
- Dependency inversion through service and repository interfaces.
- Scoped dependency injection for repositories, services and the database context.
- Asynchronous database operations and `AsNoTracking()` for read-only queries.
- Dedicated form and query models for input validation and pagination; some read-only views use domain entities.
- Post-Redirect-Get for successful form submissions.
- Operation-result enums and a structured `OrderSaveResult` for business outcomes.

---

## Database design

The application uses Microsoft SQL Server with Entity Framework Core Code First. `DetailingStudioDbContext` extends `IdentityDbContext`, so business entities and Identity data use the same configured database.

### Entity relationship diagram

![Business entity relationships](docs/images/database-relationships.png)

[Mermaid source](docs/database-relationships.mmd)

The diagram represents the nine business entities. ASP.NET Core Identity tables are omitted for clarity.

#### Entity reference

| Entity | Purpose |
| :--- | :--- |
| `Customer` | Customer contact information |
| `Vehicle` | Vehicle records and ownership |
| `VehicleCategory` | Vehicle size classification |
| `Service` | Detailing service definition and active status |
| `ServicePrice` | Price for a specific service and vehicle category |
| `DetailingOrder` | Appointment, status and notes |
| `DetailingOrderService` | Order/service relationship and historical price |
| `Expense` | Business expenditure |
| `ExpenseCategory` | Expense classification |

### Data integrity

Entity configurations are applied using Fluent API. They define relationships, keys, decimal precision, deletion behavior, unique indexes and reference data. In particular:

- `DetailingOrderService` has a composite key consisting of `DetailingOrderId` and `ServiceId`.
- `ServicePrice` has a unique index on the combination of service and vehicle category.
- Monetary fields use explicit decimal precision.
- Vehicle and expense categories are seeded through EF Core configuration.
- Identity roles and configured staff accounts are seeded at application startup.

---

## Technology stack

| Layer | Technologies |
| :--- | :--- |
| Backend | C#, .NET 10, ASP.NET Core MVC |
| Data access | Entity Framework Core 10.0.15, LINQ, SQL Server |
| Authentication | ASP.NET Core Identity, cookies, role-based authorization |
| Frontend | Razor, HTML5, CSS, Bootstrap, JavaScript, jQuery |
| Visualization | Chart.js |
| Testing | NUnit, Moq, EF Core InMemory, Microsoft.NET.Test.Sdk |
| Coverage | Coverlet, Cobertura, ReportGenerator |
| Development | Visual Studio, Git, GitHub |

---

## Installation and setup

### Prerequisites

- .NET 10 SDK (`dotnet --version`)
- Git
- Microsoft SQL Server or SQL Server LocalDB (Windows)
- EF Core CLI tools
- A modern web browser; Visual Studio is optional but recommended for local development.

The following instructions use **PowerShell** from the solution root. They create a fresh database and local staff accounts without sharing personal credentials or requiring the author's SQL Server instance.

### 1. Clone the repository

```powershell
git clone https://github.com/BorisTsenev/DetailingStudio.git
cd DetailingStudio
dotnet restore .\DetailingStudio.slnx
```

The current directory should contain `DetailingStudio.slnx` and the eight project directories.

### 2. Configure the database connection

For LocalDB, verify that an instance exists:

```powershell
sqllocaldb info
sqllocaldb start MSSQLLocalDB
```

Configure the connection in User Secrets for the **web project**. This explicitly overrides any local development connection settings in the repository.

```powershell
dotnet user-secrets set --project .\DetailingStudio\DetailingStudio.csproj `
  "ConnectionStrings:DefaultConnection" `
  'Server=(localdb)\MSSQLLocalDB;Database=DetailingStudioDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True'
```

#### Using a regular SQL Server instance instead of LocalDB

Set the same `ConnectionStrings:DefaultConnection` key with a connection string suitable for your own server. For example, with Windows authentication:

```powershell
dotnet user-secrets set --project .\DetailingStudio\DetailingStudio.csproj `
  "ConnectionStrings:DefaultConnection" `
  'Server=localhost;Database=DetailingStudioDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True'
```

Replace `localhost` with the correct server or named instance. SQL authentication can also be used with locally stored credentials. `TrustServerCertificate=True` is for the local development setup; configure a trusted certificate for production.

### 3. Configure the initial staff accounts

Public registration is disabled by design. Configure the two seed accounts before launching the application. The following example addresses are for local testing only. **Replace both password placeholders with different strong passwords of your choice.** Each password must have at least eight characters, an uppercase letter, a lowercase letter and a digit.

```powershell
$web = '.\DetailingStudio\DetailingStudio.csproj'

dotnet user-secrets set --project $web "SeedUsers:Admin:Email" "admin@example.test"
dotnet user-secrets set --project $web "SeedUsers:Admin:Password" "<YOUR_ADMIN_PASSWORD>"

dotnet user-secrets set --project $web "SeedUsers:Employee:Email" "employee@example.test"
dotnet user-secrets set --project $web "SeedUsers:Employee:Password" "<YOUR_EMPLOYEE_PASSWORD>"
```

Alternatively, in Visual Studio, right-click the web project and select **Manage User Secrets** to enter the settings locally without putting passwords into shell history.

> User Secrets are intended for development and are stored outside the repository. Do not commit credentials. In production, use an appropriate secret store or environment-based configuration.

Both accounts are created on the first successful startup if their settings are provided. Re-running the seeder does not reset existing users' passwords. The email and password must both be provided for each account being seeded.

### 4. Install EF Core tools and apply migrations

Check for the CLI:

```powershell
dotnet ef --version
```

If it is not installed, install the version matching the EF Core packages in the project:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

If an incompatible version is already installed, update or select a compatible EF Core 10 tool version.

Apply the existing migrations using the data project and the web startup project:

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'

dotnet ef database update `
  --project .\DetailingStudio.Data\DetailingStudio.Data.csproj `
  --startup-project .\DetailingStudio\DetailingStudio.csproj `
  --context DetailingStudioDbContext
```

This prepares the business and Identity tables and the configured reference data. A manual SQL script is not required. Run the migrations **before** the first application startup, because the Identity seeder requires the Identity tables.

### 5. Start the application

```powershell
dotnet dev-certs https --trust
dotnet build .\DetailingStudio.slnx
dotnet run --project .\DetailingStudio\DetailingStudio.csproj --launch-profile https
```

Open the HTTPS address displayed in the console. With the included launch settings, the default address is `https://localhost:7217`.

Sign in using the Administrator or Employee account configured in Step 3.

### 6. First-use walkthrough

1. Sign in as Administrator and create a few detailing services with category-based prices.
2. Add a customer and a vehicle, or create them directly while entering an order.
3. Create an order with at least one active service and an appointment in the current month.
4. Change the status to `Completed` and add a sample expense dated in the current month.
5. Open the Dashboard to see the financial results and charts.
6. Sign out and sign in as Employee to verify the restricted navigation and administrative access.

The application seeds reference categories and configured accounts, not a complete set of demonstration transactions. A new database therefore starts with an empty business dashboard.

#### Troubleshooting and clean installation

| Problem | Suggested check |
| :--- | :--- |
| SQL Server connection error | Confirm the instance is running and that the web project's User Secrets connection string is correct. |
| Missing Identity tables | Apply migrations before starting the application. |
| Unable to sign in on a new database | Ensure both seed settings for the intended account were configured before startup. |
| Existing seed account cannot use a newly configured password | The seeder does not reset existing passwords; use the original password or a fresh local test database. |
| HTTPS certificate error | Trust the development certificate and use the HTTPS profile. |
| EF tool or SDK mismatch | Verify .NET 10 and the EF Core tool version. |

For a clean-installation check, repeat the setup in a separate cloned directory and choose a different database name, such as `DetailingStudioCleanTestDB`, in the connection string. This avoids accidentally modifying existing business data.

---

## Testing and code coverage

The solution contains a dedicated `DetailingStudio.Services.Tests` project. Tests follow the Arrange–Act–Assert pattern and cover all six business services.

The test suite combines isolated Moq-based scenarios with EF Core InMemory service/repository tests. Each test fixture uses isolated temporary data; the real SQL Server database is not required for these tests.

| Test fixture | Declared cases | Primary scenarios |
| :--- | ---: | :--- |
| `CustomerServiceTests` | 21 | CRUD, deletion constraints, search, pagination |
| `ExpenseServiceTests` | 20 | CRUD, valid and invalid amounts, category validation |
| `VehicleServiceTests` | 39 | Owner resolution, CRUD, categories, search, pagination |
| `DashboardServiceTests` | 6 | Financial metrics, monthly boundaries, charts, recent orders |
| `ServiceServiceTests` | 27 | Price validation, service management, historical integrity |
| `OrderServiceTests` | 52 | Order creation, validation, prices, status changes, pagination |
| **Total** | **165** | All six service implementations |

### Coverage results

![Line coverage: 99.9%](https://img.shields.io/badge/LINE%20COVERAGE-99.9%25-16803C?style=for-the-badge)
![Branch coverage: 91.4%](https://img.shields.io/badge/BRANCH%20COVERAGE-91.4%25-16803C?style=for-the-badge)

| Metric | Measured result |
| :--- | ---: |
| Covered executable lines | 1,054 / 1,055 |
| Uncovered executable lines | 1 |
| Line coverage | **99.9%** |
| Covered branches | 172 / 188 |
| Branch coverage (ReportGenerator display) | **91.4%** |
| Course minimum | 65% |

**Coverage snapshot — 8 December 2026**, measured for `DetailingStudio.Services.Core`, not the complete solution. The report exceeds the course's minimum business-logic coverage requirement. The badges above describe this recorded result and are not live CI indicators.

#### View the original coverage report summary

![ReportGenerator summary showing 99.9 percent line coverage and 91.4 percent branch coverage](docs/images/test-coverage.png)

### Coverage progression during development

| Milestone | Line coverage | Branch coverage |
| :--- | :--- | ---: |
| Customer, Expense and Vehicle | `████████░░░░░░░░░░░░` 41.2% | 27.6% |
| Dashboard | `██████████░░░░░░░░░░` 49.3% | 28.7% |
| Service catalog | `██████████████░░░░░░` 69.9% | 51.0% |
| Orders | `████████████████████` **99.9%** | **91.4%** |

### Run the tests

From the solution root:

```powershell
dotnet test .\DetailingStudio.slnx
```

### Generate a fresh coverage report

Install ReportGenerator if needed:

```powershell
dotnet tool install --global dotnet-reportgenerator-globaltool
```

Collect fresh coverage data into a new results directory, then generate the HTML report for the service assembly:

```powershell
$results = "TestResults/Coverage-$(Get-Date -Format 'yyyyMMdd-HHmmss')"

dotnet test .\DetailingStudio.slnx --collect:"XPlat Code Coverage" --results-directory $results

reportgenerator "-reports:$results/**/coverage.cobertura.xml" `
  "-targetdir:CoverageReport" `
  "-reporttypes:Html" `
  "-assemblyfilters:+DetailingStudio.Services.Core"

Start-Process .\CoverageReport\index.html
```

This avoids combining older coverage files with results from the current test run. Generated coverage directories should be excluded from Git; the selected screenshot under `docs/images` can be versioned as documentation.

> High code coverage indicates that tests execute most of the service code; it does not guarantee that all possible behaviors are correct. InMemory tests do not reproduce all relational constraints, SQL translation or browser/HTTP behaviors. SQL Server and role-access smoke tests are still important.

---

## Security, validation and error handling

| Concern | Implementation |
| :--- | :--- |
| Authentication | ASP.NET Core Identity and confirmed seeded accounts |
| Authorization | Role-based access, fallback/default policies, administrative area |
| Request forgery (CSRF) | Global MVC anti-forgery validation for unsafe HTTP methods |
| SQL injection | EF Core LINQ and parameterized database queries |
| XSS | Razor's default output encoding and JSON serialization for chart data |
| Overposting / parameter manipulation | Dedicated input models, ID checks and server-side validation |
| Data validation | Data annotations, `ModelState`, service rules and EF Core configurations |
| Password policy | Minimum length, uppercase/lowercase and digit requirements |
| Authentication cookies | HttpOnly, Secure, SameSite=Lax, expiration and sliding expiration |
| HTTPS | HTTPS redirection and HSTS outside Development |
| Secret management | Configuration / User Secrets instead of committed passwords |
| Error handling | Status-code pages, custom 404/500 views and production exception middleware |

Identity lockout settings are configured; enforcement of failed-attempt counting in the Login flow should be verified before production deployment. These measures are application safeguards, not a claim of a completed penetration test or full regulatory compliance.

---

## Version control

Git and GitHub were used throughout development. The repository history records the progression from the initial MVC application to the advanced multi-project solution, including feature branches, architecture refactoring, identity and authorization, search and pagination, automated tests and documentation.

---

## AI usage

AI was used as a development assistant during this project, including ChatGPT. Its involvement was not limited to styling or spelling corrections: it also contributed code suggestions, implementation drafts and complete examples for parts of the application and its tests.

| Area | How AI assisted |
| :--- | :--- |
| Learning and planning | Explanations of ASP.NET Core, EF Core, dependency injection, design patterns and testing; planning development tasks |
| Architecture and refactoring | Suggestions and code drafts for separating projects, repositories, service interfaces, services and controllers |
| Application functionality | Assistance with CRUD implementation, validation, pricing, search, filtering, pagination and business logic |
| Security and Identity | Guidance and implementation examples for role seeding, authorization, administrative areas, registration restrictions and error handling |
| UI/UX | Razor markup, responsive layout, CSS, light/dark theme improvements and navigation |
| Debugging | Analysis of build errors, routing issues, database behavior and failing assertions |
| Automated testing | Drafting test fixtures, test cases, edge-case checks and coverage reporting commands |
| Documentation | Assistance preparing and improving this README, diagrams and installation instructions |

The author made project decisions, integrated and adapted the suggested code in the local solution, debugged issues, executed tests and reviewed the resulting behavior. This disclosure does not claim that every line was written independently or assign an unverified percentage of AI-generated code. AI is a development tool in this project, not a runtime application feature; the application does not require an AI API key or an AI service to operate.

---

## Current scope and future improvements

The current version is an educational internal management application. The following ideas are planned improvements rather than implemented features:

- Administrator UI for provisioning, deactivating and managing employee accounts.
- Separate completion and payment dates, custom reporting periods and advanced financial reports.
- Invoice and PDF generation, Excel export and customer notifications.
- More detailed audit logging and real-time dashboard updates with SignalR.
- SQL Server integration tests, HTTP authorization tests and browser end-to-end testing.
- Further decomposition of complex order-creation logic, automated CI and production deployment.

---

## Author

**Boris Tsenev**

SoftUni — ASP.NET Core Fundamentals & ASP.NET Core Advanced

[GitHub profile](https://github.com/BorisTsenev) · [Project repository](https://github.com/BorisTsenev/DetailingStudio) · [Back to top](#detailingstudio)
