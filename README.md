# BankAppUsingController

A small ASP.NET Core web app that exposes a few bank-style endpoints using **controllers** (not minimal APIs). It is a learning project that demonstrates routing, `IActionResult` return types, route parameters, and file responses.

## Table of Contents

1. [Features](#features)
2. [Tech Stack](#tech-stack)
3. [Project Structure](#project-structure)
4. [Getting Started](#getting-started)
5. [Configuration](#configuration)
6. [API Endpoints](#api-endpoints)
7. [Concepts Demonstrated](#concepts-demonstrated)
8. [Known Limitations](#known-limitations)
9. [Possible Improvements](#possible-improvements)
10. [Troubleshooting](#troubleshooting)

## Features

- Plain-text welcome message
- Account details returned as JSON
- Account statement served as a PDF file from `wwwroot`
- Current balance lookup using a route parameter, with input validation

## Tech Stack

- C# / ASP.NET Core (.NET 6 or later)
- Controller-based routing (`AddControllers` + `MapControllers`)
- Attribute routing with `[Route]`

## Project Structure

```
BankAppUsingController/
├── Controllers/
│   └── BankController.cs      # All endpoints
├── wwwroot/
│   └── final+344.pdf          # Dummy account statement
└── Program.cs                 # App startup and service registration
```

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) 6.0 or later
- Visual Studio 2022, VS Code, or any editor with the .NET CLI

### Run the project

```bash
git clone <your-repo-url>
cd BankAppUsingController
dotnet run
```

The console prints the URL the app is listening on (for example `https://localhost:5001`). Open it in a browser or call it with a tool like curl or Postman.

## Configuration

### Startup (`Program.cs`)

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();   // registers controller support
var app = builder.Build();

app.UseRouting();
app.MapControllers();                // maps [Route] attributes to actions

app.Run();
```

- `AddControllers()` is enough here because the app returns content, JSON, and files only.
- If you later use `RedirectToAction`, views, or TempData, switch to `AddControllersWithViews()`.

### Statement PDF path

`/account-statement` currently reads the file from a **hard-coded absolute path**:

```csharp
var path = Path.Combine(
    @"C:\Users\User\Desktop\MyProjects\ASP.NET CORE\BankAppUsingController\wwwroot",
    "final+344.pdf");
```

You must change this to match your machine, or use the portable approach described in [Possible Improvements](#possible-improvements).

## API Endpoints

| Method | Route                                   | Description                          | Response type        |
|--------|-----------------------------------------|--------------------------------------|----------------------|
| GET    | `/`                                     | Welcome message                      | `text/plain`         |
| GET    | `/account-details`                      | Account info                         | `application/json`   |
| GET    | `/account-statement`                    | Dummy account statement              | `application/pdf`    |
| GET    | `/get-current-balance/{accountNumber}`  | Current balance for an account       | `text/plain`         |

### `GET /`

Returns a welcome message.

```
Welcome to the Best Bank
```

### `GET /account-details`

Returns the account as JSON. Property names are camelCase by default.

```json
{
  "accountNumber": 1001,
  "accountHolderName": "Example Name",
  "curentBalance": 5000
}
```

> The property is spelled `CurentBalance` (one "r") in the source, so the JSON key matches that spelling.

### `GET /account-statement`

Reads `final+344.pdf` from `wwwroot` and returns it as a `FileContentResult` with content type `application/pdf`. The browser displays it inline.

| Status | Meaning                                  |
|--------|------------------------------------------|
| 200    | PDF returned                             |
| 500    | File missing or path is wrong (see [Troubleshooting](#troubleshooting)) |

### `GET /get-current-balance/{accountNumber:int?}`

Returns the account balance as plain text.

| Request                        | Status | Body                                |
|--------------------------------|--------|-------------------------------------|
| `/get-current-balance/1001`    | 200    | `5000`                              |
| `/get-current-balance`         | 404    | `Account Number should be supplied` |
| `/get-current-balance/1234`    | 400    | `Account Number should be 1001`     |
| `/get-current-balance/abc`     | 404    | (route constraint fails, no match)  |

## Concepts Demonstrated

- **`IActionResult` return types:** `Content`, `Json`, `BadRequest`, `NotFound`, `FileContentResult`
- **Attribute routing:** `[Route("/path")]` on individual actions
- **Optional route parameters with constraints:** `{accountNumber:int?}`
- **Reading route values:** `Request.RouteValues["accountNumber"]`
- **Anonymous objects:** used as lightweight data and read through a local `var` (they cannot be read through an `object` field)
- **Serving files:** `File.ReadAllBytes` + `FileContentResult`

## Known Limitations

- **Hard-coded file path** in `AccountStatement`, so the app breaks on any other machine.
- **No HTTP method restriction.** `[Route]` accepts every verb (POST, PUT, DELETE, etc.). Use `[HttpGet]` to limit each action to GET.
- **Hard-coded data.** The account is defined inside the actions (and duplicated in two of them) rather than coming from a data source.
- **No error handling** if the PDF is missing; the action throws and returns a 500.
- **`UseStaticFiles()` is not enabled,** so files in `wwwroot` are *not* served directly by URL. The PDF is only reachable through `/account-statement`.

## Possible Improvements

**Use `IWebHostEnvironment` instead of an absolute path**

```csharp
private readonly IWebHostEnvironment _env;

public BankController(IWebHostEnvironment env) => _env = env;

[HttpGet("/account-statement")]
public IActionResult AccountStatement()
{
    var path = Path.Combine(_env.WebRootPath, "final+344.pdf");

    if (!System.IO.File.Exists(path))
        return NotFound("Statement not found");

    return PhysicalFile(path, "application/pdf");
}
```

`PhysicalFile` streams the file instead of loading it all into memory, which is better for an existing file on disk.

**Other ideas**

- Use `[HttpGet]` instead of `[Route]`
- Replace the anonymous object with a `record Account(...)` and share one instance
- Return `Ok(...)` / `NotFound(...)` consistently with a JSON error shape
- Read the account from a service or database
- Add authentication before exposing account data

## Troubleshooting

| Problem | Cause | Fix |
|---------|-------|-----|
| `UnauthorizedAccessException: Access to the path '...\wwwroot' is denied` | The path points at the **folder**, not a file. Often `Path.Combine` was given only one argument. | Pass the filename as a second argument to `Path.Combine`. |
| `FileNotFoundException` / 500 on `/account-statement` | PDF name or location doesn't match the code. | Confirm `final+344.pdf` exists in `wwwroot` and the name is exact. |
| `InvalidOperationException: No service for type 'ITempDataDictionaryFactory'` | Using `RedirectToAction` with `AddControllers()`. | Use `AddControllersWithViews()`. |
| `/get-current-balance` always returns 404 | Route key typo (`"accountNuber"`). | Use the exact key `"accountNumber"`. |
| Cannot read `CurentBalance` from the account | Anonymous object stored in an `object` field. | Declare it with `var` inside the action, or use `dynamic`. |
