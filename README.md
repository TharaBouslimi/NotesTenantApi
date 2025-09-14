# NotesTenantApi (.NET 8) — Tenant-aware Notes CRUD

## Overview

This API implements tenant-aware CRUD operations for Notes with proper validation and error handling.

**Note structure:**
```json
{
  "id": "guid",
  "tenantId": "string",
  "patientId": "string", 
  "author": "string",
  "text": "string",
  "createdAt": "UTC datetime"
}
```

**Key Features:**
- ✅ Tenant isolation enforced via `X-Tenant-Id` header
- ✅ Complete CRUD operations (Create, Read, Update, Delete)
- ✅ Data validation with proper error responses
- ✅ SQLite database with automatic schema creation
- ✅ Swagger UI for API documentation and testing
- ✅ Clean, maintainable code structure

## Requirements

- .NET 8 SDK
- (Optional) dotnet-ef for migrations (not required for this sample)

## Quick Start

1. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

2. **Run the application:**
   ```bash
   dotnet run
   ```

3. **Access Swagger UI:**
   - Navigate to: `https://localhost:5001/swagger/index.html`
   - Or check console output for the actual port

## API Endpoints

All requests **MUST** include the `X-Tenant-Id` header. Requests without this header will return `401 Unauthorized`.

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/notes` | Create a new note |
| GET | `/api/notes` | List all notes for tenant (optional `?patientId=` filter) |
| GET | `/api/notes/{id}` | Get specific note by ID |
| PUT | `/api/notes/{id}` | Update existing note |
| DELETE | `/api/notes/{id}` | Delete note |

## Request/Response Examples

### Create Note
```bash
curl -k -X POST "https://localhost:5001/api/notes" \
  -H "Content-Type: application/json" \
  -H "X-Tenant-Id: tenant-1" \
  -d '{
    "patientId": "patient-123",
    "author": "Dr. Smith",
    "text": "Patient stable, vitals OK."
  }'
```

**Response (201 Created):**
```json
{
  "id": "123e4567-e89b-12d3-a456-426614174000",
  "tenantId": "tenant-1",
  "patientId": "patient-123",
  "author": "Dr. Smith",
  "text": "Patient stable, vitals OK.",
  "createdAt": "2024-01-15T10:30:00Z"
}
```

### List Notes
```bash
# Get all notes for tenant
curl -k -X GET "https://localhost:5001/api/notes" \
  -H "X-Tenant-Id: tenant-1"

# Filter by patient ID
curl -k -X GET "https://localhost:5001/api/notes?patientId=patient-123" \
  -H "X-Tenant-Id: tenant-1"
```

### Get Specific Note
```bash
curl -k -X GET "https://localhost:5001/api/notes/123e4567-e89b-12d3-a456-426614174000" \
  -H "X-Tenant-Id: tenant-1"
```

### Update Note
```bash
curl -k -X PUT "https://localhost:5001/api/notes/123e4567-e89b-12d3-a456-426614174000" \
  -H "Content-Type: application/json" \
  -H "X-Tenant-Id: tenant-1" \
  -d '{
    "patientId": "patient-123",
    "author": "Dr. Alice",
    "text": "Updated note text"
  }'
```

### Delete Note
```bash
curl -k -X DELETE "https://localhost:5001/api/notes/123e4567-e89b-12d3-a456-426614174000" \
  -H "X-Tenant-Id: tenant-1"
```

## Validation Rules

- **Required fields:** `patientId`, `author`, `text`
- **Text length:** 1-2000 characters
- **Tenant ID:** Must be provided in `X-Tenant-Id` header for all requests

## Error Responses

| Status Code | Description | Example |
|-------------|-------------|---------|
| 400 | Validation errors | Missing required fields, text too long |
| 401 | Missing tenant header | `{"error": "Missing required header 'X-Tenant-Id'."}` |
| 403 | Tenant mismatch | Trying to access note from different tenant |
| 404 | Note not found | Note ID doesn't exist |

## Tenant Isolation

- Each tenant can only see and modify their own notes
- Attempting to access a note from a different tenant returns `403 Forbidden`
- Notes are automatically scoped to the tenant specified in the `X-Tenant-Id` header

## Database

- **SQLite** database file: `notes.db` (created automatically)
- **Schema:** Automatically created on first run
- **Location:** Project root directory

To switch to in-memory database for testing, modify `Program.cs`:
```csharp
builder.Services.AddDbContext<NotesDbContext>(options =>
    options.UseInMemoryDatabase("notes"));
```

## Project Structure

```
NotesTenantApi/
├── Controllers/
│   └── NotesController.cs          # API endpoints
├── Data/
│   └── NotesDbContext.cs           # Entity Framework context
├── Dtos/
│   ├── CreateNoteDto.cs            # Create request model
│   ├── UpdateNoteDto.cs            # Update request model
│   └── NoteDto.cs                  # Response model
├── Middleware/
│   └── TenantMiddleware.cs         # Tenant validation
├── Models/
│   └── Note.cs                     # Entity model
├── Services/
│   ├── ITenantProvider.cs          # Tenant service interface
│   └── TenantProvider.cs           # Tenant service implementation
├── NotesTenantApi.csproj           # Project file
├── Program.cs                      # Application entry point
└── README.md                       # This file
```

## Testing Tips

1. **Use Swagger UI** for interactive testing
2. **Test tenant isolation:** Create notes with different `X-Tenant-Id` values
3. **Test validation:** Try requests with missing or invalid data
4. **Test error cases:** Access non-existent notes, wrong tenant IDs

## Development Notes

- Clean, minimal implementation without external dependencies
- Easy to extend with authentication/authorization
- Ready for unit testing with xUnit and WebApplicationFactory
- Follows .NET 8 best practices and conventions
