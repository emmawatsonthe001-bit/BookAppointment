# BookAppointment - Production-Ready API

A modern, production-ready appointment booking API built with ASP.NET Core 7, EF Core, and PostgreSQL.

## Architecture

### Layers
- **Controllers**: HTTP API endpoints with full validation and error handling
- **Services**: Business logic layer with comprehensive logging
- **Repository**: Data access layer with pagination and filtering
- **Models**: Domain entities with audit trails
- **DTOs**: Input/output models with validation attributes
- **Middleware**: Global exception handling and error responses

### Key Features
✅ Pagination & Filtering (by department, date range)  
✅ Input Validation with Data Annotations  
✅ Global Exception Handling Middleware  
✅ Structured Logging (Console, Debug)  
✅ Repository Pattern for Data Access  
✅ Health Checks Endpoint  
✅ CORS Support  
✅ API Versioning (v1)  
✅ Standardized API Responses  
✅ Environment-based Configuration  
✅ EF Core Migrations with PostgreSQL  

## Project Structure

```
backend/
├── Controllers/          # HTTP API endpoints
├── DTOs/                 # Data Transfer Objects
├── Models/               # Domain entities
├── Services/             # Business logic
│   ├── IAppointmentService.cs
│   ├── AppointmentService.cs
│   ├── IAIService.cs
│   └── OpenAIService.cs
├── Repositories/         # Data access
│   ├── IAppointmentRepository.cs
│   └── AppointmentRepository.cs
├── Data/                 # EF Core context
│   └── AppointmentDbContext.cs
├── Middleware/           # Request/response processing
│   └── ExceptionHandlingMiddleware.cs
├── Migrations/           # Database migrations
├── Utils/                # Helper utilities
│   └── ApiResponse.cs
├── Program.cs            # Application startup
├── appsettings.json      # Default configuration
├── appsettings.Development.json
├── appsettings.Production.json
└── BookAppointment.csproj
```

## API Endpoints

### Appointments
```
GET    /api/v1/appointment              - Get all appointments (paginated)
GET    /api/v1/appointment/{id}         - Get appointment by ID
GET    /api/v1/appointment/department/{dept} - Filter by department
GET    /api/v1/appointment/date-range   - Filter by date range
POST   /api/v1/appointment              - Create appointment
PUT    /api/v1/appointment/{id}         - Update appointment
DELETE /api/v1/appointment/{id}         - Delete appointment
```

### Health
```
GET    /health                          - Health check status
```

## Setup Instructions

### Prerequisites
- .NET 7 SDK
- PostgreSQL 12+
- Visual Studio Code or Visual Studio

### Installation

1. **Update Database Connection**
   ```bash
   # Edit appsettings.Development.json
   # Update ConnectionStrings with your PostgreSQL credentials
   ```

2. **Apply Migrations**
   ```bash
   cd backend
   dotnet ef database update
   ```

3. **Run the Application**
   ```bash
   dotnet run
   ```

   The API will start at: `https://localhost:5001` or `http://localhost:5000`

### Configuration

#### Environment Variables
```
ASPNETCORE_ENVIRONMENT=Development|Production
ConnectionStrings__DefaultConnection=<PostgreSQL_connection_string>
OpenAI__ApiKey=<your_openai_api_key>
```

#### Logging Levels
- **Development**: Information level for detailed logs
- **Production**: Warning level for performance

## Request/Response Examples

### Create Appointment
```bash
POST /api/v1/appointment
Content-Type: application/json

{
  "patientName": "John Doe",
  "start": "2026-04-25T14:00:00Z",
  "durationMinutes": 30,
  "department": "Cardiology"
}
```

**Response (201 Created):**
```json
{
  "success": true,
  "message": "Appointment created successfully",
  "data": {
    "id": "f47ac10b-58cc-4372-a567-0e02b2c3d479",
    "patientName": "John Doe",
    "start": "2026-04-25T14:00:00Z",
    "durationMinutes": 30,
    "department": "Cardiology",
    "status": "Confirmed",
    "createdAt": "2026-04-18T10:30:00Z",
    "aiNote": "Suggested note: Patient John Doe for Cardiology on 2026-04-25 14:00."
  },
  "timestamp": "2026-04-18T10:30:00Z"
}
```

### Get All Appointments with Pagination
```bash
GET /api/v1/appointment?page=1&pageSize=10
```

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Appointments retrieved successfully",
  "data": [
    {
      "id": "f47ac10b-58cc-4372-a567-0e02b2c3d479",
      "patientName": "John Doe",
      "start": "2026-04-25T14:00:00Z",
      "durationMinutes": 30,
      "department": "Cardiology",
      "status": "Confirmed",
      "createdAt": "2026-04-18T10:30:00Z",
      "aiNote": null
    }
  ],
  "total": 42,
  "timestamp": "2026-04-18T10:30:00Z"
}
```

### Error Response
```json
{
  "statusCode": 404,
  "message": "Appointment not found",
  "timestamp": "2026-04-18T10:30:00Z"
}
```

## Advanced Features

### Pagination
All list endpoints support pagination:
- `page`: Page number (default: 1)
- `pageSize`: Items per page (default: 10, max: 100)

### Filtering
- **By Department**: `/api/v1/appointment/department/Cardiology`
- **By Date Range**: `/api/v1/appointment/date-range?start=2026-04-01&end=2026-04-30`

### Input Validation
All DTOs include validation:
- PatientName: 2-100 characters required
- DurationMinutes: 15-480 minutes required
- Department: 2-50 characters required

### Logging
Structured logging is configured by environment:
- **Development**: Console + Debug providers
- **Production**: Event Log provider (Windows only)

### Health Checks
Monitor API health: `GET /health`

## Deployment

### Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["BookAppointment.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet build -c Release

FROM mcr.microsoft.com/dotnet/aspnet:7.0
WORKDIR /app
COPY --from=build /src/bin/Release/net7.0 .
EXPOSE 80
ENTRYPOINT ["dotnet", "BookAppointment.dll"]
```

### Running Migrations in Production
```bash
dotnet ef database update --configuration Release
```

## Database Schema

### Appointments Table
```sql
CREATE TABLE "Appointments" (
    "Id" UUID PRIMARY KEY,
    "PatientName" VARCHAR(100) NOT NULL,
    "Start" TIMESTAMP NOT NULL,
    "DurationMinutes" INT NOT NULL,
    "Department" VARCHAR(50) NOT NULL,
    "Status" VARCHAR(50),
    "AiNote" TEXT,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP
)
```

## Best Practices Implemented

1. **Separation of Concerns**: Clean architecture with distinct layers
2. **SOLID Principles**: Dependency injection, interfaces for abstractions
3. **Error Handling**: Global middleware for consistent error responses
4. **Logging**: Structured logging with context information
5. **Pagination**: Prevent large result sets with configurable page size
6. **Validation**: Input validation on DTOs with meaningful error messages
7. **Async/Await**: Fully asynchronous operations for scalability
8. **API Versioning**: Version routes for API evolution
9. **Documentation**: XML comments and Swagger/OpenAPI support
10. **Environment Configuration**: Environment-specific settings

## Testing

### Running Tests (if added)
```bash
dotnet test
```

## Monitoring & Troubleshooting

### Check Logs
```bash
# Development
dotnet run
# Check console output for detailed logs

# Production
# Check Event Viewer (Windows) for application logs
```

### Database Connection Issues
1. Verify PostgreSQL is running: `psql -U postgres`
2. Check connection string in appsettings file
3. Verify database exists: `\l` in psql
4. Check user permissions: `\du` in psql

### Performance Tuning
- Add database indexes for frequently queried columns
- Implement caching layer (Redis) for read-heavy operations
- Consider query optimization for large date ranges
- Monitor slow queries in PostgreSQL logs

## Security Considerations

- [ ] Add Authentication (JWT Bearer tokens)
- [ ] Add Authorization (Role-based access control)
- [ ] Implement rate limiting
- [ ] Add request logging middleware
- [ ] Validate and sanitize all inputs
- [ ] Use parameterized queries (EF Core does this automatically)
- [ ] Add HTTPS enforcement
- [ ] Implement API key authentication for external services
- [ ] Add audit trails for sensitive operations
- [ ] Use secrets management for sensitive configuration

## Future Enhancements

1. **Authentication & Authorization**: JWT bearer tokens, role-based access
2. **Caching**: Redis integration for frequently accessed data
3. **Search**: Full-text search for appointments
4. **Notifications**: Email/SMS notifications for appointments
5. **Reporting**: Advanced analytics and reporting
6. **Integration**: Calendar sync (Google, Outlook)
7. **Real-time Updates**: SignalR for live appointment updates
8. **Payment Processing**: Integration with payment providers
9. **Multi-tenancy**: Support for multiple organizations
10. **Mobile API**: Optimized endpoints for mobile clients

## Contributing

Follow the established patterns:
- Use dependency injection for all services
- Add appropriate logging statements
- Include validation in DTOs
- Write async methods for I/O operations
- Use the repository pattern for data access

## License

MIT License

## Support

For issues and questions, contact the development team.
