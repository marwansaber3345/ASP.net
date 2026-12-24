# ASP.NET Core MVC Practice: Items, Customers & Categories

A small inventory and customer management app for learning ASP.NET Core MVC. The repository is one project, `FirstASP`, that grows as new concepts are added.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-code--first-CC2927?logo=microsoftsqlserver&logoColor=white)

## What this is

| Part | What's in the app | What's being practiced |
| --- | --- | --- |
| Items | List, add, edit, and confirm deletion of items with a name, a price, and an optional category. The list shows the price, the created date, and the category name (or `No Category` when the item has none). A duplicate item name is rejected on create and edit. | Razor forms, model binding and validation, redirecting after a POST, loading related data with EF Core `Include`, and an async list query that takes the request's `CancellationToken`. |
| Customers | List, add, edit, and confirm deletion of customers with a name, an email, and an age. A duplicate email is rejected on create and edit. | The same MVC form flow with Data Annotations: `[Required]`, `[StringLength(100)]`, `[EmailAddress]`. |
| Categories | List every category with the number of items in it, add, edit, and confirm deletion. A duplicate name is rejected on create and edit. | A second full CRUD flow on top of a generic repository, loading the related items with `Include`, and filling the item dropdown from the database. |

All three modules follow the same path: Razor view, controller action, EF Core, SQL Server. POST actions use anti-forgery validation and redirect back to the list with a `TempData` success message, which the list view shows as a dismissible banner.

Data access is not uniform yet. `CategoryController` does everything through a generic repository (`IRepositories<T>`, implemented by `MainRepositorie<T>` and registered as an open generic in `Program.cs`). `CustomerController` uses the repository for its edit lookup and the `DbContext` for the rest. `ItemController` uses `DbContext` directly. The Items and Customers list actions are async (`ToListAsync` with the request's cancellation token); create, edit, and delete are still synchronous.

## Tech stack

| Layer | What it uses |
| --- | --- |
| Framework | ASP.NET Core MVC on .NET 10 |
| Data access | EF Core 10 with SQL Server, code-first migrations |
| Data patterns | Constructor injection, a generic repository over `DbContext`, `TempData` for post-redirect-get messages |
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
├── Data/               Dbcontextapp, the EF Core context
├── Migrations/         dbitems, CustomersTabel, and Category
├── Models/             item, ClsCustomer, ClsCategory, ErrorViewModel
├── Repositories/       Base/IRepositories.cs and MainRepositorie.cs, the generic repository
├── Views/              Razor views by controller and a shared layout
├── wwwroot/            Bootstrap, jQuery, the validation scripts, site CSS and JS
├── FirstASP.csproj     The single web project
├── FirstASP.slnx       Solution file
├── Program.cs          Services, middleware, and routes
└── appsettings.json    Default configuration, including the SQL Server connection name
```

## Database

Three code-first migrations build the schema: `dbitems` creates the `items` table, `CustomersTabel` creates the `Customers` table, and `Category` creates the `Categories` table plus a nullable `items.Categoryid` foreign key and its index. Column types follow the models: `items.Name` and `Customers.Email` are `nvarchar(max)`, `Customers.Name` is `nvarchar(100)`, `Categories.Name` is `nvarchar(60)`, and `items.Price` is `decimal(18,2)`. There is no seed data, so a fresh database starts with no categories, items, or customers.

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

- Validation that matches the database columns: a maximum length on item names and customer emails, and a range on price and age.
- Input models for the POST actions instead of binding the entity itself.
- Paging and sorting on the three lists.
- Finishing the move to one data-access style, and async versions of the remaining actions.
- A test project. Authentication and a REST API are not implemented here.

## Notes

This is a learning project, not production code. The commit history shows how it grew: items and customers first, then edit and delete with `TempData`, then item categories, then async list queries with a repository layer, then category management with its own pages.

**Marwan Saber** | [github.com/marwansaber3345](https://github.com/marwansaber3345)
