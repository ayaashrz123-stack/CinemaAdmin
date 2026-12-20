# HTTP smoke checks

The script exercises the app's real MVC endpoints and checks the rendered HTML, anti-forgery tokens, SQLite persistence, file uploads and CRUD results.

Requirements: Python 3 and `lxml` (`python -m pip install lxml`).

Start the application on port 5098 with a **separate test database**, not your existing submission data.

PowerShell, from the solution directory:

```powershell
$env:ConnectionStrings__CinemaDatabase="Data Source=qa-test.db"
dotnet run --project CinemaAdmin/CinemaAdmin.csproj
```

Bash:

```bash
ConnectionStrings__CinemaDatabase="Data Source=qa-test.db" dotnet run --project CinemaAdmin/CinemaAdmin.csproj
```

In a second terminal:

```sh
python Tests/http_smoke.py
```

The script creates and modifies fictional QA records, checks the operations and deletes its records at the end. Use an empty test database if rerunning after an interrupted test.
