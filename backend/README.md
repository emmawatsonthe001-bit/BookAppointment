# BookAppointment Backend

- Requires .NET SDK (recommended: .NET 7)
- Restore/build/run:

```powershell
cd bookappointment\backend
dotnet restore
dotnet build
dotnet run
```

- The API exposes `POST /api/appointment` and `GET /api/appointment`.
- Configure AI key in `appsettings.json` (the `OpenAI` section) or use a secrets store.
