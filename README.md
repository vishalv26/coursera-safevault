# SafeVault (Secure Code Project)

This folder contains a secure-backend scaffold demonstrating secure coding practices (input validation, parameterized queries), simple authentication/authorization (demo middleware + role-based attribute), tests, and a Copilot reflection.

## What is included
- `Backend` — ASP.NET Core Web API with `VaultController` for storing `Secret` items.
  - Model validation with `DataAnnotations` prevents invalid input.
  - `DbService` uses `Microsoft.Data.Sqlite` and parameterized queries to prevent SQL injection.
  - `FakeAuthMiddleware` and `AuthorizeRoleAttribute` implement a minimal RBAC demo for protected endpoints.
- `Tests` — xUnit tests that validate model validation behavior.
- `COPILOT_REFLECTION.md` — explains how Copilot assisted.

## Run locally (backend)
Requirements: .NET 7 SDK.
From `SafeVault/Backend`:
```powershell
dotnet restore
dotnet run --urls "https://localhost:5010"
```
This will create a `safevault.db` SQLite file in the backend folder.

### Notes on testing
From `SafeVault/Tests` run:
```powershell
cd SafeVault\Tests
dotnet test
```

## Security notes
- All SQL uses parameterized queries (`@param`) via `Microsoft.Data.Sqlite` to block SQL injection.
- Input validation uses `DataAnnotations` and controller `ModelState` checks to prevent malformed data.
- The `FakeAuthMiddleware` is for demo/testing only; replace with real auth (JWT, Identity) for production.

## GitHub submission (5 pts)
Initialize and push to remote repository (example):
```powershell
cd SafeVault
git init
git add .
git commit -m "Initial SafeVault secure scaffold"
git remote add origin https://github.com/yourusername/your-safevault-repo.git
git branch -M main
git push -u origin main
```
