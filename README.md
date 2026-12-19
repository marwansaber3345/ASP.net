# ASP.NET Core MVC Practice: Items & Customers

A small inventory and customer management app for learning ASP.NET Core MVC. The repository is one project, `FirstASP`, that grows as new concepts are added.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-code--first-CC2927?logo=microsoftsqlserver&logoColor=white)

## What this is

| Part | What's in the app | What's being practiced |
| --- | --- | --- |
| Items | List, add, edit, and confirm deletion of items. The list shows price, created date, and the category name (or `No Category`). | Razor forms, model binding and validation, redirecting after a POST, and loading related data with EF Core `Include`. |
| Customers | List, add, edit, and confirm deletion of customer records with a name, email, and age. | Reusing the MVC form flow with Data Annotations like `[StringLength]` and `[EmailAddress]`. Both modules use `TempData` for success messages after redirects. |
| Categories | An item can belong to one category, and one category can have many items. The item create and edit forms can pick an existing category or leave it blank. | Adding an optional foreign key with a code-first migration and filling a Razor dropdown from the database. There is no category management page or seed data yet. |

Both modules follow the same path: Razor view, controller action, EF Core `DbContext`, SQL Server. The controllers use anti-forgery validation on POST actions. `Program.cs` sets up dependency injection, middleware, and routing.

## Tech stack

| Layer | What it uses |
| --- | --- |
| Framework | ASP.NET Core MVC on .NET 10 |
| Data access | EF Core 10 with SQL Server, code-first |
| Views | Razor, Bootstrap, custom CSS |
| Tooling | .NET CLI, `dotnet ef`, Visual Studio solution file |

## Project structure

```text
.
├── Controllers/        Home, item, and customer actions
├── Data/               Dbcontextapp for items, customers, and categories
├── Migrations/         dbitems, CustomersTabel, and Category
├── Models/             item, ClsCustomer, ClsCategory, ErrorViewModel
├── Views/              Razor views by controller and a shared layout
├── wwwroot/            Static assets, including site CSS and JavaScript
├── FirstASP.csproj     The single web project
├── Program.cs          App setup and routes
└── appsettings.json    Default configuration, including the SQL Server connection name
```

## Running it locally

Install the **.NET 10 SDK** and use a **SQL Server** instance you can connect to. Set `ConnectionStrings:MyConnectionString` to your own development database. You can override it with the `ConnectionStrings__MyConnectionString` environment variable instead of editing the tracked config file. Keep real database passwords out of Git.

```bash
git clone https://github.com/marwansaber3345/ASP.net.git
cd ASP.net

# If the EF CLI is not already installed:
dotnet tool install --global dotnet-ef --version "10.0.*"

# After configuring your SQL Server connection:
dotnet ef database update
dotnet run --launch-profile http
```

Open the URL printed in the console and choose **Items** or **Customers** from the navbar. A fresh database has no categories, so leave the category blank until category rows exist in your development database.

## What comes next

- Tighten validation and handling of missing records in the edit and delete flows.
- Decide how to add and manage categories from the app.
- Practice async EF Core queries. Repository abstraction, Identity, and a REST API are not implemented in this project.

## Notes

This is a learning project, not production code. The commit history shows how the project grew from simple list and create screens to edit, delete, and item categories.

**Marwan Saber** | [github.com/marwansaber3345](https://github.com/marwansaber3345)
