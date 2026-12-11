# Vehicle Service Management API (Module 6 – ASP.NET Core & REST API)

## Project Overview
A RESTful Web API built with **ASP.NET Core 8** for managing garage and dealership **Vehicle Service Orders**. The project follows clean multi-layer architecture (`Controllers`, `Services`, `IRepository`, `Repository`, `DAL`, `Models`, `DTOs`, `Exceptions`, `Properties`), Dependency Injection, Data Annotations validation, Entity Framework Core In-Memory persistence, and **Swagger / OpenAPI** documentation.

## Features
- **Full RESTful CRUD Endpoints**: Create, read, update, patch workflow status, and delete vehicle service orders.
- **Clean Repository & DAL Separation**: `VehicleServiceOrderRepository` abstracts `VehicleServiceDbContext` behind `IVehicleServiceOrderRepository`.
- **Custom Domain Exception Handling**: Uses `ServiceOrderNotFoundException` to return clean HTTP `404 Not Found` payloads.
- **Query Filtering & Validation**: Filter orders by `ServiceStatus` or vehicle registration plate with validated DTOs.

## API Endpoints
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/serviceorders` | List all service orders (optional `status` & `registrationNumber` filters) |
| `GET` | `/api/serviceorders/{id}` | Get details of a specific service order |
| `POST` | `/api/serviceorders` | Book a new vehicle service appointment |
| `PUT` | `/api/serviceorders/{id}` | Update service order details |
| `PATCH` | `/api/serviceorders/{id}/status` | Update service workflow status |
| `DELETE` | `/api/serviceorders/{id}` | Remove a service order |

## Technologies Used
- **ASP.NET Core 8.0 Web API**
- **Entity Framework Core In-Memory (`8.0.11`)**
- **Swashbuckle / Swagger UI (`6.9.0`)**
- **C# 12 & Data Annotations Validation**

## Folder Structure
```text
Module6-Vehicle-Service-Management-API/
├── Controllers/
│   └── ServiceOrdersController.cs              # REST API endpoints & HTTP status mapping
├── DAL/
│   └── VehicleServiceDbContext.cs              # EF Core DbContext & seed data
├── DTOs/
│   ├── CreateServiceOrderDto.cs                # POST request payload with validation
│   ├── UpdateServiceOrderDto.cs                # PUT request payload with validation
│   └── ServiceOrderResponseDto.cs              # Clean API response model
├── Exceptions/
│   └── ServiceOrderNotFoundException.cs        # Custom domain not-found exception
├── IRepository/
│   └── IVehicleServiceOrderRepository.cs       # Data access contract
├── Models/
│   ├── ServiceStatus.cs                        # Service lifecycle enum
│   └── VehicleServiceOrder.cs                  # Domain entity model
├── Properties/
│   └── launchSettings.json                     # Local dev launch & Swagger profile
├── Repository/
│   └── VehicleServiceOrderRepository.cs        # EF Core repository implementation
├── Services/
│   ├── IVehicleServiceOrderService.cs          # Business service interface
│   └── VehicleServiceOrderService.cs           # Business logic & DTO mapping
├── Program.cs                                  # DI container, middleware & Swagger setup
├── appsettings.json                            # Application configuration
├── appsettings.Development.json                # Development environment settings
├── VehicleServiceManagement.Api.http           # Sample HTTP test requests
├── VehicleServiceManagement.Api.csproj         # Web API project file
├── .gitignore                                  # Standard .NET git ignore rules
└── README.md                                   # API setup & execution guide
```

## Setup & Execution Instructions
1. Ensure the **.NET 8.0 SDK** is installed.
2. Navigate to `Module6-Vehicle-Service-Management-API`:
   ```bash
   dotnet restore
   dotnet build
   dotnet run
   ```
3. Open `http://localhost:5060/swagger` in your browser to test all endpoints interactively.
