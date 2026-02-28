# Architettura Sistema

Architettura completa del sistema di gestione appuntamenti.

## Overview

Sistema full-stack con architettura a 3 tier:
- **Frontend**: SPA React (presentazione)
- **Backend**: API REST ASP.NET Core (business logic)
- **Database**: MySQL su OVH (persistenza)

```
┌─────────────────────────────────────────────────────┐
│                   Browser Client                    │
│              React SPA (Port 5173)                  │
└─────────────────────┬───────────────────────────────┘
                      │ HTTP/HTTPS
                      │ JSON API
┌─────────────────────▼───────────────────────────────┐
│              ASP.NET Core Backend                   │
│                 (Port 5000)                         │
│  ┌─────────────────────────────────────────────┐   │
│  │         Controllers (API Layer)             │   │
│  └──────────────┬──────────────────────────────┘   │
│  ┌─────────────▼──────────────────────────────┐   │
│  │         Services (Business Logic)          │   │
│  └──────────────┬──────────────────────────────┘   │
│  ┌─────────────▼──────────────────────────────┐   │
│  │    Repositories (Data Access Layer)        │   │
│  └──────────────┬──────────────────────────────┘   │
└─────────────────┼───────────────────────────────────┘
                  │ Entity Framework Core
                  │ MySQL Provider
┌─────────────────▼───────────────────────────────┐
│            MySQL Database (OVH)                 │
│  Users, Clients, Services, Appointments, etc.   │
└─────────────────────────────────────────────────┘
```

## Frontend Architecture

### Tecnologie
- **React 18**: Libreria UI
- **TypeScript**: Type safety
- **Vite**: Build tool e dev server
- **React Router**: Client-side routing
- **Axios**: HTTP client per API

### Struttura Cartelle
```
Frontend/
├── src/
│   ├── components/      # Componenti React riutilizzabili
│   │   ├── Calendar/    # Componente calendario
│   │   ├── AppointmentForm/
│   │   ├── ClientList/
│   │   └── ...
│   ├── pages/           # Pagine (routes)
│   │   ├── Home.tsx
│   │   ├── Appointments.tsx
│   │   ├── Clients.tsx
│   │   └── ...
│   ├── services/        # API services
│   │   ├── api.ts       # Axios instance
│   │   ├── authService.ts
│   │   ├── appointmentService.ts
│   │   └── ...
│   ├── hooks/           # Custom React hooks
│   │   ├── useAuth.ts
│   │   ├── useAppointments.ts
│   │   └── ...
│   ├── utils/           # Utility functions
│   ├── styles/          # CSS/SCSS
│   └── types/           # TypeScript types
└── public/              # Static assets
```

### Component Pattern
```typescript
// Componente tipico
interface Props {
  id: number;
  onUpdate: (data: Data) => void;
}

export const MyComponent: React.FC<Props> = ({ id, onUpdate }) => {
  const [data, setData] = useState<Data | null>(null);

  useEffect(() => {
    // Fetch data
  }, [id]);

  return (
    // JSX
  );
};
```

### State Management
- **Local State**: useState per stato componente
- **Context API**: Per autenticazione e dati globali
- **Custom Hooks**: Per logica riutilizzabile

### API Integration
```typescript
// services/api.ts
import axios from 'axios';

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Interceptor per JWT
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export default api;
```

## Backend Architecture

### Tecnologie
- **ASP.NET Core 8.0**: Framework
- **Entity Framework Core**: ORM
- **Pomelo MySQL**: MySQL provider
- **JWT Bearer**: Autenticazione
- **Swagger**: API documentation
- **BCrypt**: Password hashing

### Architettura a Layers

#### 1. Controllers Layer
Gestisce richieste HTTP e routing.

```csharp
[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _service;

    [HttpGet]
    public async Task<ActionResult<List<AppointmentDto>>> GetAll()
    {
        var appointments = await _service.GetAllAsync();
        return Ok(appointments);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<AppointmentDto>> Create(CreateAppointmentDto dto)
    {
        var appointment = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
    }
}
```

#### 2. Services Layer
Business logic e orchestrazione.

```csharp
public interface IAppointmentService
{
    Task<List<AppointmentDto>> GetAllAsync();
    Task<AppointmentDto?> GetByIdAsync(int id);
    Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto);
    Task<bool> DeleteAsync(int id);
}

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _repository;
    private readonly IClientRepository _clientRepository;

    // Implementazione con business logic
}
```

#### 3. Repository Layer
Accesso dati con Entity Framework.

```csharp
public interface IAppointmentRepository
{
    Task<List<Appointment>> GetAllAsync();
    Task<Appointment?> GetByIdAsync(int id);
    Task<Appointment> CreateAsync(Appointment entity);
    Task UpdateAsync(Appointment entity);
    Task DeleteAsync(int id);
}

public class AppointmentRepository : IAppointmentRepository
{
    private readonly ApplicationDbContext _context;

    public async Task<List<Appointment>> GetAllAsync()
    {
        return await _context.Appointments
            .Include(a => a.Client)
            .Include(a => a.Service)
            .Where(a => !a.IsDeleted)
            .OrderBy(a => a.StartDateTime)
            .ToListAsync();
    }
}
```

#### 4. Models Layer
Entities del database.

```csharp
public class Appointment
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }

    // Relazioni
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    // ...
}
```

#### 5. DTOs Layer
Data Transfer Objects per API.

```csharp
public record AppointmentDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public DateTime StartDateTime { get; init; }
    public DateTime EndDateTime { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public string ServiceName { get; init; } = string.Empty;
}

public record CreateAppointmentDto
{
    public string Title { get; init; } = string.Empty;
    public DateTime StartDateTime { get; init; }
    public int ClientId { get; init; }
    public int ServiceId { get; init; }
}
```

### Dependency Injection
```csharp
// Program.cs
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
// ...
```

### Middleware Pipeline
```
Request
  ↓
CORS Middleware
  ↓
Authentication Middleware (JWT)
  ↓
Authorization Middleware
  ↓
Controller Action
  ↓
Exception Handler Middleware
  ↓
Response
```

## Database Architecture

### Entity Framework Core

#### DbContext
```csharp
public class ApplicationDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    // ...

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurazioni Fluent API
    }
}
```

#### Migrations
```bash
# Crea migrazione
dotnet ef migrations add NomeMigrazione

# Applica migrazione
dotnet ef database update
```

### Connection Pooling
```csharp
// Program.cs
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString),
        mysqlOptions =>
        {
            mysqlOptions.EnableRetryOnFailure(maxRetryCount: 3);
        });
});
```

## Security

### Autenticazione JWT
```
User Login
  ↓
Validate Credentials
  ↓
Generate JWT Token (expires 60min)
  ↓
Return Token to Client
  ↓
Client stores in localStorage
  ↓
Client sends token in Authorization header
  ↓
Backend validates token
```

### Password Hashing
```csharp
// Registration
var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

// Login
bool isValid = BCrypt.Net.BCrypt.Verify(password, storedHash);
```

### CORS
```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});
```

## API Design

### RESTful Endpoints
```
GET    /api/appointments          # Lista tutti
GET    /api/appointments/{id}     # Dettaglio
POST   /api/appointments          # Crea nuovo
PUT    /api/appointments/{id}     # Aggiorna
DELETE /api/appointments/{id}     # Cancella (soft)

GET    /api/clients
POST   /api/clients
PUT    /api/clients/{id}
DELETE /api/clients/{id}

GET    /api/services
POST   /api/services
...
```

### Response Format
```json
{
  "success": true,
  "data": {
    "id": 1,
    "title": "Appuntamento"
  },
  "message": "Operazione completata"
}
```

### Error Handling
```json
{
  "success": false,
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "Dati non validi",
    "details": [
      "Email non valida",
      "Data appuntamento nel passato"
    ]
  }
}
```

## Performance

### Frontend
- **Code Splitting**: Lazy loading routes
- **Memoization**: React.memo, useMemo
- **Virtualization**: Per liste lunghe
- **Debouncing**: Input search

### Backend
- **Eager Loading**: Include() per evitare N+1
- **Pagination**: Sempre per liste
- **Caching**: Response caching per dati statici
- **Connection Pool**: Max 5 connessioni simultanee

### Database
- **Indici**: Su FK e campi filtrati
- **Query Optimization**: EXPLAIN per query lente
- **Soft Delete**: Evita DELETE fisiche

## Scalability

### Horizontal Scaling
- Frontend: Static hosting (CDN)
- Backend: Multiple instances dietro load balancer
- Database: Master-replica per read scaling

### Caching Strategy
```
Browser Cache
  ↓
API Response Cache
  ↓
Database Query Cache
  ↓
MySQL
```

## Deployment

### Development
- Frontend: Vite dev server (5173)
- Backend: dotnet run (5000)
- Database: MySQL OVH remoto

### Production
- Frontend: Build statico su CDN
- Backend: Docker container su OVH VPS
- Database: MySQL OVH con backup automatico
- HTTPS: Let's Encrypt
- Reverse Proxy: NGINX

## Monitoring

### Logging
```csharp
// ASP.NET Core logging
_logger.LogInformation("Appointment created: {Id}", appointment.Id);
_logger.LogError(ex, "Error creating appointment");
```

### Health Checks
```csharp
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>();

app.MapHealthChecks("/health");
```

## Best Practices

### Code Quality
- TypeScript strict mode
- C# nullable reference types
- Async/await everywhere
- Dependency Injection
- SOLID principles

### Testing
- Unit tests (Services)
- Integration tests (Controllers)
- E2E tests (Playwright)

### Git Workflow
- Feature branches
- Pull requests
- Code review
- Semantic commits
