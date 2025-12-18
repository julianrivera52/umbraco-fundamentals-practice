# Umbraco Fundamentals Practice

## How to Run the Project

1. **Restore dependencies** (if needed):

dotnet restore

2. **Run the project**:

dotnet run

3. **Access the site**:
- Website: [http://localhost:5000](http://localhost:5000) (default for .NET 8 web apps; check console output for actual URL)
- Umbraco Backoffice: [http://localhost:5000/umbraco](http://localhost:5000/umbraco)

4. **Admin User**:
The admin user is created during the first run via the Umbraco installer in the browser.
- credentials:
  - username: `julian.rivera@adagetech.com`
  - password: `h0JZxHE7!*`

## Key Folders and Files

- `Views/` – Contains page templates (Razor views).
- `Views/Partials/` – Contains partial views for reusable UI components.
- `umbraco/config/` – Contains Umbraco configuration files.
- `appsettings.json` – Application and Umbraco settings (database, logging, etc).

---

Umbraco will run locally after following the above steps. If you have not set up an admin user, the installer will prompt you to create one on first launch.

