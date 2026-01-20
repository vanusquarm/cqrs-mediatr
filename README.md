# .NET 8.0 CQRS with MediatR API

A complete implementation of a Web API using the CQRS pattern with MediatR, Entity Framework Core (SQLite), and Clean Architecture principles.

## Features
- **CQRS Pattern**: Separation of Concerns between Reads (Queries) and Writes (Commands).
- **MediatR**: Decouples the API controllers from the business logic handlers.
- **Clean Architecture**: Domain, Application, Infrastructure, and API layers.
- **SQLite Database**: Works out of the box without external database installation.
- **Auto-Migration**: Database is created and schema applied automatically on first run.
- **Swagger UI**: Integrated for easy API testing.

## Prerequisites
- .NET 8.0 SDK

## Installation & Setup

1.  Extract the files into a folder named `CqrsApi`.
2.  Open your terminal in the root directory.

## How to Run

1.  **Restore dependencies**:
    dotnet restore

2.  **Run the application**:
    dotnet run --project src/CqrsApi.Api/CqrsApi.Api.csproj

3.  **Access the API**:
    - Swagger UI: `http://localhost:5000/swagger` (or the port shown in your terminal)
    - The API uses a local SQLite file named `CqrsApi.db` which will be created automatically.

## Usage Examples

### Create a Product (Command)
**POST** `/api/products`
    {
      "name": "Gaming Laptop",
      "description": "High performance laptop",
      "price": 1200.50
    }

### Get All Products (Query)
**GET** `/api/products`

## Project Structure
- `src/CqrsApi.Domain`: Core entities (Product). No dependencies.
- `src/CqrsApi.Application`: MediatR commands, queries, and interfaces. Business logic stays here.
- `src/CqrsApi.Infrastructure`: EF Core DbContext and database configuration.
- `src/CqrsApi.Api`: Controllers and Program.cs configuration.

## Troubleshooting
- **Database errors**: If the database fails to initialize, delete the `CqrsApi.db` file in the Api project folder and restart the app.
- **Port conflicts**: If port 5000/5001 is in use, check the terminal output for the alternative URL assigned by Kestrel.
