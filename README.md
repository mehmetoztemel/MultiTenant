# MultiTenant

This repository provides an example implementation of a multi-tenant architecture using .NET 9. It demonstrates a "database per tenant" approach where a central database manages tenants and users, while each tenant has its own isolated database for its specific data.

## Key Features

- **Multi-Tenancy Model**: Each tenant (company) has a separate, isolated SQL Server database.
- **Centralized Tenant Management**: A main database stores user accounts and company (tenant) information, including connection details for their respective databases.
- **Dynamic DbContext**: The `CompanyDbContext` is dynamically configured at runtime based on the tenant identified in the incoming request.
- **JWT Authentication**: Secure authentication using JSON Web Tokens. User roles and claims are included in the token.
- **Tenant Identification**: Tenants are resolved via a custom `X-Company-Id` HTTP header.
- **EF Core Migrations**: Separate migrations for the main application and for the tenant databases. Includes services to manage and apply migrations to tenant databases individually or in bulk.
- **API-First Design**: A clean RESTful API with controllers for authentication, company management, tenant-specific data (products), and tenant database migrations.
- **Centralized Exception Handling**: Custom middleware for consistent error responses across the API.
- **Modern API Documentation**: Integrated with Scalar for a rich API interaction experience.

## Architecture Overview

The system is composed of two main database contexts:

1.  **`ApplicationDbContext` (Main Database)**
    - Manages shared entities like `AppUser` (users) and `Company` (tenants).
    - The `Company` entity stores metadata for each tenant, including the server, database name, and credentials required to connect to their specific database.
    - Handles user authentication and the relationships between users and the companies they have access to (`AppUserCompany` join table).

2.  **`CompanyDbContext` (Tenant Database)**
    - Manages tenant-specific data, such as `Product`.
    - It is a scoped service that gets instantiated per request.
    - `TenantMiddleware` extracts the tenant identifier from the `X-Company-Id` header.
    - `TenantService` uses this identifier to fetch the tenant's connection details from the main database.
    - The `CompanyDbContext` then uses these details to connect to the correct tenant database.

## Getting Started

### Prerequisites

- .NET 9 SDK
- SQL Server (or SQL Server Express)

### Installation & Setup

1.  **Clone the repository:**
    ```bash
    git clone https://github.com/mehmetoztemel/MultiTenant.git
    cd MultiTenant
    ```

2.  **Configure the Main Database:**
    Open `appsettings.json` and update the `DefaultConnection` string to point to your SQL Server instance. This will be the connection for the main database (`MainDb`).

    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=localhost;Database=MainDb;Trusted_Connection=True;Encrypt=True;MultipleActiveResultSets=True;TrustServerCertificate=True;"
    }
    ```

3.  **Run the application:**
    ```bash
    dotnet run
    ```
    The application will automatically apply Entity Framework migrations to create and set up the `MainDb` on startup.

4.  **Access the API Documentation:**
    Once the application is running, navigate to `/scalar/v1` in your browser (e.g., `http://localhost:5217/scalar/v1`) to view and interact with the API endpoints.

## API Usage Workflow

The typical workflow for using the API is as follows:

1.  **Register a User**
    - `POST /api/auth/register`
    - Create a new user. By default, users have the "User" role. To create tenants, a user needs the "Admin" role, which can be set directly in the database for now.

2.  **Create a Company (Tenant)**
    - `POST /api/companies` (Requires "Admin" role)
    - Provide company details and the connection information for its dedicated database. The application will create a record in the `MainDb` and then attempt to connect to the tenant's database to apply the initial migrations.
    - **Body Example:**
      ```json
      {
        "name": "Tenant A Corp",
        "fullAddress": "123 Innovation Drive",
        "taxDepartment": "TechCity",
        "taxNumber": "1234567890",
        "server": "localhost",
        "databaseName": "TenantA_Db",
        "userId": "", // Optional: for SQL authentication
        "password": "" // Optional: for SQL authentication
      }
      ```

3.  **Assign a User to a Company**
    - `POST /api/companies/addusertocompany` (Requires "Admin" role)
    - Links an existing user to a company, granting them access.

4.  **Log In**
    - `POST /api/auth/login`
    - Authenticate to receive a JWT. The response will include a list of companies the user has access to.

5.  **Access Tenant Data**
    - To access a tenant's resources (e.g., products), you must provide two headers with your request:
      - `Authorization`: `Bearer <Your-JWT>`
      - `X-Company-Id`: `<The-GUID-of-the-Company>`
    - **Example: Create a Product**
      - `POST /api/products`
      - **Headers:**
        - `Authorization: Bearer ey...`
        - `X-Company-Id: 3fa85f64-5717-4562-b3fc-2c963f66afa6`
      - **Body:**
        ```json
        {
          "name": "New Awesome Product",
          "description": "This is a great product.",
          "price": 99.99
        }
        ```

6.  **Manage Tenant Migrations**
    - Use the endpoints under `/api/TenantMigration` to manage database schema updates for tenants. This is crucial when you evolve your `CompanyDbContext`.
    - `GET /api/TenantMigration/pending/{companyId}`: See if a tenant's database has pending migrations.
    - `POST /api/TenantMigration/migrate/{companyId}`: Apply pending migrations to a single tenant.
    - `POST /api/TenantMigration/migrate-all`: Apply pending migrations to all active tenants.
