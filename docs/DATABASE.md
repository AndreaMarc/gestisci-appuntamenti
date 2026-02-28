# Schema Database MySQL

Database per gestione appuntamenti libero professionista.

## Configurazione

- **Database**: MySQL 8.0+
- **Charset**: utf8mb4 (supporto emoji e caratteri speciali)
- **Collation**: utf8mb4_unicode_ci
- **Hosting**: OVH (server remoto)

## Tabelle

### Users
Utenti del sistema (libero professionista/amministratore).

```sql
CREATE TABLE Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Email VARCHAR(255) NOT NULL UNIQUE,
    PasswordHash VARCHAR(500) NOT NULL,
    FullName VARCHAR(200) NOT NULL,
    Role VARCHAR(50) DEFAULT 'User',

    -- Audit fields
    IsDeleted BOOLEAN DEFAULT FALSE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    DeletedAt DATETIME NULL,

    INDEX IX_Users_Email (Email),
    INDEX IX_Users_IsDeleted (IsDeleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

### Clients
Anagrafica clienti del professionista.

```sql
CREATE TABLE Clients (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(200) NOT NULL,
    Email VARCHAR(255),
    Phone VARCHAR(50),
    Notes VARCHAR(1000),

    -- Audit fields
    IsDeleted BOOLEAN DEFAULT FALSE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    DeletedAt DATETIME NULL,

    INDEX IX_Clients_Email (Email),
    INDEX IX_Clients_Phone (Phone),
    INDEX IX_Clients_IsDeleted (IsDeleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

### Services
Servizi offerti dal professionista.

```sql
CREATE TABLE Services (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(200) NOT NULL,
    Description VARCHAR(1000),
    Price DECIMAL(10,2) NOT NULL,
    DurationMinutes INT NOT NULL DEFAULT 60,
    Color VARCHAR(7), -- Colore per calendario (#RRGGBB)

    -- Audit fields
    IsDeleted BOOLEAN DEFAULT FALSE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    DeletedAt DATETIME NULL,

    INDEX IX_Services_IsDeleted (IsDeleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

### Appointments
Appuntamenti prenotati.

```sql
CREATE TABLE Appointments (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Title VARCHAR(200) NOT NULL,
    StartDateTime DATETIME NOT NULL,
    EndDateTime DATETIME NOT NULL,
    Notes VARCHAR(1000),
    Status VARCHAR(50) DEFAULT 'Scheduled', -- Scheduled, Confirmed, Completed, Cancelled

    -- Foreign Keys
    ClientId INT NOT NULL,
    ServiceId INT NOT NULL,

    -- Audit fields
    IsDeleted BOOLEAN DEFAULT FALSE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    DeletedAt DATETIME NULL,

    FOREIGN KEY (ClientId) REFERENCES Clients(Id) ON DELETE RESTRICT,
    FOREIGN KEY (ServiceId) REFERENCES Services(Id) ON DELETE RESTRICT,

    INDEX IX_Appointments_StartDateTime (StartDateTime),
    INDEX IX_Appointments_Status (Status),
    INDEX IX_Appointments_ClientId (ClientId),
    INDEX IX_Appointments_ServiceId (ServiceId),
    INDEX IX_Appointments_IsDeleted (IsDeleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

### Availabilities
Disponibilità orari settimanali del professionista.

```sql
CREATE TABLE Availabilities (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    DayOfWeek INT NOT NULL, -- 0=Domenica, 1=Lunedì, ..., 6=Sabato
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    IsActive BOOLEAN DEFAULT TRUE,

    -- Audit fields
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

    INDEX IX_Availabilities_DayOfWeek (DayOfWeek),
    INDEX IX_Availabilities_IsActive (IsActive)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

### Settings
Impostazioni applicazione (chiave-valore).

```sql
CREATE TABLE Settings (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    `Key` VARCHAR(100) NOT NULL UNIQUE,
    `Value` VARCHAR(1000),

    -- Audit fields
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

    INDEX IX_Settings_Key (`Key`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

## Relazioni

```
Users (1) ----< (N) [Sistema - non usato per ora]

Clients (1) ----< (N) Appointments
Services (1) ----< (N) Appointments

Appointments (N) >---- (1) Clients
Appointments (N) >---- (1) Services
```

## Indici

Tutti gli indici sono stati creati per ottimizzare le query più comuni:

- **Email/Phone lookup**: Ricerca clienti
- **StartDateTime**: Query calendario per data
- **Status**: Filtro appuntamenti per stato
- **IsDeleted**: Soft delete (filtro record attivi)
- **Foreign Keys**: Join performance

## Soft Delete

Tutte le tabelle principali implementano soft delete:
- Campo `IsDeleted` (BOOLEAN)
- Campo `DeletedAt` (DATETIME nullable)
- Le query filtrano automaticamente `WHERE IsDeleted = FALSE`

## Audit Fields

Ogni tabella include:
- `CreatedAt`: Data/ora creazione
- `UpdatedAt`: Data/ora ultimo aggiornamento
- `DeletedAt`: Data/ora cancellazione (soft delete)

## Migrazioni Entity Framework

```bash
# Creare migrazione
dotnet ef migrations add NomeMigrazione

# Applicare migrazione
dotnet ef database update

# Rollback
dotnet ef database update PreviousMigrationName

# Rimuovere ultima migrazione
dotnet ef migrations remove
```

## Seed Data

Dati iniziali da inserire:

### User Admin
```sql
INSERT INTO Users (Email, PasswordHash, FullName, Role)
VALUES ('admin@example.com', '$2a$11$...', 'Amministratore', 'Admin');
```

### Availabilities Default (Lun-Ven 9-18)
```sql
INSERT INTO Availabilities (DayOfWeek, StartTime, EndTime) VALUES
(1, '09:00', '18:00'), -- Lunedì
(2, '09:00', '18:00'), -- Martedì
(3, '09:00', '18:00'), -- Mercoledì
(4, '09:00', '18:00'), -- Giovedì
(5, '09:00', '18:00'); -- Venerdì
```

### Settings
```sql
INSERT INTO Settings (`Key`, `Value`) VALUES
('BusinessName', 'Il Mio Studio'),
('BusinessAddress', 'Via Roma 1, 00100 Roma'),
('BusinessPhone', '+39 123 456 7890'),
('BusinessEmail', 'info@studiomio.it'),
('AppointmentDuration', '60'),
('TimeZone', 'Europe/Rome');
```

## Query Comuni

### Appuntamenti del giorno
```sql
SELECT a.*, c.FullName AS ClientName, s.Name AS ServiceName
FROM Appointments a
JOIN Clients c ON a.ClientId = c.Id
JOIN Services s ON a.ServiceId = s.Id
WHERE DATE(a.StartDateTime) = CURDATE()
  AND a.IsDeleted = FALSE
ORDER BY a.StartDateTime;
```

### Prossimi appuntamenti cliente
```sql
SELECT a.*, s.Name AS ServiceName
FROM Appointments a
JOIN Services s ON a.ServiceId = s.Id
WHERE a.ClientId = ?
  AND a.StartDateTime > NOW()
  AND a.IsDeleted = FALSE
ORDER BY a.StartDateTime
LIMIT 10;
```

### Slot disponibili per un giorno
```sql
-- Query complessa che considera:
-- 1. Disponibilità configurata
-- 2. Appuntamenti già prenotati
-- 3. Durata servizio richiesto
```

## Performance Tips

1. **Indici**: Tutti i campi usati in WHERE/JOIN sono indicizzati
2. **Soft Delete**: Sempre filtrare `IsDeleted = FALSE`
3. **Pagination**: Usare LIMIT/OFFSET per liste lunghe
4. **Connection Pool**: Configurato in Program.cs (max 5 connessioni)
5. **Query Optimization**: Usare `EXPLAIN` per analizzare query lente
