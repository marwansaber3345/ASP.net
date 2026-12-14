# ASP.NET Core MVC Practice: Items & Customers

A small inventory and customer management app I am building while learning ASP.NET Core MVC. Every lesson I finish goes straight into this project, so the repo grows with the course.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-code--first-CC2927?logo=microsoftsqlserver&logoColor=white)

## What this is

Two working modules on top of SQL Server:

- **Items:** list every item in the inventory and add a new one (name, price, created date).
- **Customers:** list customers with their age and email, and add a new one.

Both follow the same path: Razor view, controller action, `DbContext`, SQL Server. The tables are created with EF Core code-first migrations, not by hand.

## What I am learning

I am on lesson 26 of the ASP.NET Core course I am following. Everything below is code I wrote and ran in this repo:

- [x] The MVC request pipeline in `Program.cs`: service registration, middleware order, routing
- [x] Controllers and actions, returning views and redirecting after a POST
- [x] Razor views, the shared layout, and Tag Helpers for links and forms
- [x] Model binding and validation with Data Annotations (`[Required]`, `[StringLength]`, `[EmailAddress]`)
- [x] Anti-forgery tokens on every POST
- [x] EF Core `DbContext`, `DbSet`s, and dependency injection of the context into controllers
- [x] Code-first migrations, two so far: `dbitems` and `CustomersTabel`
- [x] Styling the views with custom CSS on top of Bootstrap

## Tech stack

| Layer | What I used |
| --- | --- |
| Framework | ASP.NET Core MVC on .NET 10 |
| Data access | EF Core 10 with SQL Server, code-first |
| Views | Razor, Bootstrap, custom CSS |
| Tooling | `dotnet ef` migrations, Visual Studio |

## Project structure

```text
.
├── Controllers/        HomeController, ItemController, CustomerController
├── Data/               Dbcontextapp, the EF Core context
├── Migrations/         code-first migrations for items and customers
├── Models/             item, ClsCustomer, ErrorViewModel
├── Views/              Razor views per controller and the shared layout
├── wwwroot/            Bootstrap, jQuery, site CSS
├── Program.cs          app setup: MVC, DbContext, middleware
└── appsettings.json    connection string
```

## Running it locally

Requirements: .NET 10 SDK, SQL Server (LocalDB or Express), and the EF CLI (`dotnet tool install --global dotnet-ef`).

```bash
git clone https://github.com/marwansaber3345/ASP.net.git
cd ASP.net

# point MyConnectionString in appsettings.json at your SQL Server instance
dotnet ef database update
dotnet run
```

Then open the URL printed in the console and use the **Items** and **Customers** links in the navbar.

## What comes next

- Edit and delete actions for both modules (the buttons in the Items table are there, the actions are not yet)
- Async queries with `ToListAsync`
- Moving data access behind a repository layer
- Authentication with ASP.NET Core Identity, then a REST API

## Notes

This is a learning project, not production code. I keep the commits small and close to the lessons, so I can look back and see how each idea was added.

---

**Marwan Saber** | [github.com/marwansaber3345](https://github.com/marwansaber3345)
