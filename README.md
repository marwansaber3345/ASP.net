# ASP.NET Core MVC Practice: Items, Customers & Categories

A small inventory and customer management app for learning ASP.NET Core MVC. The repository is one project, `FirstASP`, that grows as new concepts are added.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-code--first-CC2927?logo=microsoftsqlserver&logoColor=white)

## What this is

| Part | What's in the app | What's being practiced |
| --- | --- | --- |
| Items | List, add, edit, and confirm deletion of items with a name, a price, and an optional category. The list shows the price, the created date, and the category name (or `No Category` when the item has none). A duplicate name is rejected on create and edit, and the database refuses one too. Editing an item keeps its original created date. | Razor forms, model binding and validation, redirecting after a POST, loading a related entity with EF Core `Include`, async queries that take the request's `CancellationToken`, and updating the row loaded from the database instead of the entity posted back. |
| Customers | List, add, edit, and confirm deletion of customers with a name, an email, and an age. A duplicate email is rejected on create and edit, and the database refuses one too. | The same MVC form flow with Data Annotations: `[Required]`, `[StringLength]`, `[EmailAddress]`, `[Range]`. |
| Categories | List every category with the number of items in it, add, edit, and confirm deletion. A duplicate name is rejected on create and edit, and the database refuses one too. | A second full CRUD flow on top of a generic repository, `Include` with an expression instead of a string, counting related rows, and filling the item dropdown from the database. |

All three modules follow the same path: Razor view, controller action, repository, EF Core, SQL Server. Every action is async and accepts the request's `CancellationToken`. POST actions use anti-forgery validation and redirect back to the list with a `TempData` success message, which the list view shows as a dismissible banner.

Data access goes through one place. All three controllers read and write through a single Unit of Work, `IUnitOfWorkcs`, implemented by `Unitofwork`, which owns the `DbContext` and exposes one generic repository per entity (`category`, `customer`, `item`), each an `IRepositories<T>` built by `MainRepositorie<T>` on that same context. No controller touches `DbContext` directly, and `Program.cs` registers the Unit of Work instead of the open generic repository. The repositories only stage changes: `Add`, `Update`, and `Delete` no longer save, and `SaveChangesAsync` is called from one place, `Unitofwork.CommitChangesAsync`, once per write action. List and duplicate-check queries run with `AsNoTracking`, while edit and delete load the tracked row so the change is saved in place. Related data is included with an expression, `i => i.Category!` and `c => c.items`, so a mistyped property fails at compile time rather than at runtime.

Validation matches the columns. `item.Name` is capped at 100 characters, `ClsCategory.Name` at 60, `ClsCustomer.Name` at 100, and the email at 256 with `[EmailAddress]`; `Price` and `age` have ranges. The uniqueness the controllers check in code is also enforced by the database: `Categories.Name`, `items.Name`, and `Customers.Email` each carry a unique index, created in the `fix-bugs` migration.

Database write errors are logged, not swallowed. Saving happens in the Unit of Work: `Unitofwork.CommitChangesAsync` catches `DbUpdateException`, logs it with the exception through `ILogger`, and returns `false` instead of throwing, so a failed save reaches the controller as a normal result and is never reported twice. The controllers return a message that names the database as the cause, and they do not log the failure a second time. Delete actions take an id rather than the posted entity, re-check that the row still exists, and return 404 when it does not.

## Tech stack

| Layer | What it uses |
| --- | --- |
| Framework | ASP.NET Core MVC on .NET 10 |
| Data access | EF Core 10 with SQL Server, code-first migrations |
| Data patterns | Constructor injection, a generic repository over `DbContext` behind a Unit of Work that owns the context and saves, async EF Core calls, `TempData` for post-redirect-get messages |
| Views | Razor, Bootstrap, Bootstrap Icons, and per-page CSS inside each view |
| Tooling | .NET CLI, `dotnet ef`, the `FirstASP.slnx` solution file |

## Pages

The layout has a navbar and a footer linking Home, Items, Customers, Categories, and Privacy. The home page shows a card for each of the three modules with links to its list and create pages.

| Route | What it shows |
| --- | --- |
| `/` | Home, with a card per module |
| `/Item` | Items list, plus create, edit, and delete |
| `/Customer` | Customers list, plus create, edit, and delete |
| `/Category` | Categories list, plus create, edit, and delete |
| `/Home/Privacy` | The static privacy page from the template |
| `/Home/Error` | The error page used when an unhandled exception reaches the middleware in production |

## Project structure

```text
.
├── Controllers/        Home, Item, Customer, and Category actions
├── Data/               Dbcontextapp, the EF Core context and its model rules
├── Migrations/         dbitems, CustomersTabel, Category, and fix-bugs
├── Models/             item, ClsCustomer, ClsCategory, ErrorViewModel
├── Repositories/       Base/IRepositories.cs, Base/IUnitOfWorkcs.cs, MainRepositorie.cs, and UnitOfwork.cs, the repository and Unit of Work layer
├── Views/              Razor views by controller and a shared layout
├── wwwroot/            Bootstrap, jQuery, the validation scripts, site CSS and JS
├── FirstASP.csproj     The single web project
├── FirstASP.slnx       Solution file
├── Program.cs          Services, middleware, and routes
└── appsettings.json    Default configuration, including the SQL Server connection name
```

## Database

Four code-first migrations build the schema: `dbitems` creates the `items` table, `CustomersTabel` creates the `Customers` table, `Category` creates the `Categories` table plus a nullable `items.Categoryid` foreign key and its index, and `fix-bugs` sets the column lengths and adds the three unique indexes. Column types follow the models: `items.Name` is `nvarchar(100)` and unique, `items.Price` is `decimal(18,2)`, `Customers.Name` is `nvarchar(100)`, `Customers.Email` is `nvarchar(256)` and unique, `Categories.Name` is `nvarchar(60)` and unique, and `items.Categoryid` is a nullable `int`. There is no seed data, so a fresh database starts with no categories, items, or customers.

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

Open the URL printed in the console (`http://localhost:5168` with the `http` profile) and use the navbar. A fresh database has no categories, so create one on the Categories page before you pick a category for an item.

## What comes next

- Input models for the POST actions instead of binding the entity itself.
- Paging and sorting on the three lists.
- The Categories list still loads every item of every category to show the count; a projection with `Select` would send one query and one number per row.
- Renaming `IRepositories` and `MainRepositorie` to `IRepository` and `Repository`.
- A test project. Authentication and a REST API are not implemented here.

## Notes

This is a learning project, not production code. The commit history shows how it grew: items and customers first, then edit and delete with `TempData`, then item categories, then async list queries with a repository layer, then category management with its own pages, then a pass that fixed the edit and delete bugs, moved all three controllers onto the repository, and added the validation and unique indexes.

**Marwan Saber** | [github.com/marwansaber3345](https://github.com/marwansaber3345)
