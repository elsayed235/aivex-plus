# Aivex Plus Trading: website and dashboard

ASP.NET Core 10 (MVC), EF Core and SQLite. One project serves the public site and the dashboard.

## Run locally

Needs the .NET 10 SDK.

    dotnet run --project AivexPlus.Web --launch-profile http

- Site: http://localhost:5280 (`/en` and `/ar`)
- Dashboard: http://localhost:5280/admin
- First run on a new machine: create `AivexPlus.Web/appsettings.Development.json` (git ignores it) with the first admin account. It is only used when the database has no admin. Password: 10 characters or more, with small letters and digits.

      { "Admin": { "Email": "you@example.com", "Password": "..." } }

## Where things live

| Path | What |
| --- | --- |
| `Data/Catalog.cs` | Every editable text, image, colour and setting, with its default. The dashboard forms are built from it. |
| `Data/Seed.cs` | Starting lists: services, goods, regions, ports, steps, company details. Runs once. |
| `Views/Site/Index.cshtml` | The public page. `wwwroot/css/site.css` and `wwwroot/js/site.js` go with it. |
| `Areas/Admin` | The dashboard. |
| `App_Data` | The live database, uploaded images and encryption keys. **Back up this folder.** |

To make a new text editable, add one line to `Catalog.Texts` and use `loc-key="your.key"` in the view.

## Deploy

Step by step, for Linux and Windows: [DEPLOYMENT.md](DEPLOYMENT.md) (Arabic). The server files are in `deploy/`.

A release never includes `App_Data` or the local sign-in.
