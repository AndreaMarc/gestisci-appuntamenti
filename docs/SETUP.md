# Guida Setup - Gestione Appuntamenti

Guida completa per configurare il progetto in ambiente di sviluppo.

## Prerequisiti

### Software Richiesto
- **.NET 8.0 SDK**: [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js 20+**: [Download](https://nodejs.org/)
- **MySQL 8.0+**: Server OVH remoto (credenziali richieste)
- **Git**: Per version control

### Verifica Installazione
```bash
dotnet --version  # Dovrebbe mostrare 8.0.x
node --version    # Dovrebbe mostrare v20.x o superiore
npm --version     # Dovrebbe mostrare 10.x o superiore
```

## Setup Passo-Passo

### 1. Clone Repository
```bash
git clone <url-repository>
cd gestisci-appuntamenti
```

### 2. Configurazione Database MySQL OVH

#### 2.1 Ottieni Credenziali OVH
Dal pannello OVH, ottieni:
- IP server MySQL
- Porta (default 3306)
- Nome database
- Username
- Password

#### 2.2 Crea file .env Backend
Crea `Backend/.env`:

```env
# MySQL OVH Configuration
DB_HOST=51.68.xxx.xxx
DB_PORT=3306
DB_NAME=gestisci_appuntamenti
DB_USER=your_mysql_user
DB_PASSWORD=your_secure_password
DB_CHARSET=utf8mb4

# JWT Configuration
JWT_SECRET=genera-una-chiave-segreta-di-almeno-32-caratteri-casuali

# Application
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=http://localhost:5000
FRONTEND_URL=http://localhost:5173
```

**Importante**: Non committare mai il file `.env` su Git!

#### 2.3 Test Connessione
```bash
cd Backend
dotnet run
```

Dovresti vedere:
```
✅ Connesso a MySQL OVH
```

Se vedi errori, verifica:
- [ ] IP server corretto
- [ ] Porta 3306 aperta nel firewall OVH
- [ ] Credenziali corrette
- [ ] Database esiste sul server
- [ ] Utente ha permessi sul database

### 3. Setup Backend

#### 3.1 Restore Packages
```bash
cd Backend
dotnet restore
```

#### 3.2 Crea Migrazione Iniziale
```bash
dotnet ef migrations add InitialCreate
```

Questo crea la migrazione per le tabelle del database.

#### 3.3 Applica Migrazione
```bash
dotnet ef database update
```

Questo crea tutte le tabelle su MySQL OVH.

#### 3.4 Avvia Backend
```bash
dotnet run
```

Il backend sarà disponibile su:
- API: `http://localhost:5000`
- Swagger UI: `http://localhost:5000/swagger`

### 4. Setup Frontend

#### 4.1 Installa Dipendenze
```bash
cd Frontend
npm install
```

#### 4.2 Crea file .env Frontend (opzionale)
Crea `Frontend/.env`:

```env
VITE_API_URL=http://localhost:5000/api
```

#### 4.3 Avvia Frontend
```bash
npm run dev
```

Il frontend sarà disponibile su `http://localhost:5173`

### 5. Verifica Setup

#### 5.1 Backend
- Apri `http://localhost:5000/swagger`
- Dovresti vedere la documentazione API Swagger

#### 5.2 Frontend
- Apri `http://localhost:5173`
- Dovresti vedere la homepage dell'applicazione

#### 5.3 Database
Connettiti al database MySQL OVH e verifica che le tabelle siano state create:

```sql
SHOW TABLES;
```

Dovresti vedere:
- Users
- Clients
- Services
- Appointments
- Availabilities
- Settings
- __EFMigrationsHistory

## Problemi Comuni

### Errore: Connessione Database Fallita
```
❌ Errore connessione database: Unable to connect to any of the specified MySQL hosts
```

**Soluzione**:
1. Verifica IP server in `.env`
2. Controlla firewall OVH (porta 3306 aperta)
3. Verifica credenziali database
4. Testa connessione da MySQL Workbench

### Errore: Porta già in uso
```
Failed to bind to address http://localhost:5000: address already in use
```

**Soluzione**:
```bash
# Windows
netstat -ano | findstr :5000
taskkill /PID <pid> /F

# Linux/Mac
lsof -i :5000
kill -9 <pid>
```

### Errore: EF Core Tools non trovati
```
Could not execute because the specified command or file was not found.
```

**Soluzione**:
```bash
dotnet tool install --global dotnet-ef
```

### Errore: Node modules non trovati
```
Cannot find module 'react'
```

**Soluzione**:
```bash
cd Frontend
rm -rf node_modules
npm install
```

## Seed Data Iniziale

### Creare Utente Admin
```bash
cd Backend
dotnet run --seed
```

Oppure manualmente:
```sql
INSERT INTO Users (Email, PasswordHash, FullName, Role)
VALUES ('admin@example.com', '<hash-bcrypt>', 'Admin', 'Admin');
```

Per generare hash password:
```csharp
using BCrypt.Net;
var hash = BCrypt.HashPassword("password123");
Console.WriteLine(hash);
```

### Configurare Disponibilità Default
```sql
INSERT INTO Availabilities (DayOfWeek, StartTime, EndTime, IsActive) VALUES
(1, '09:00:00', '18:00:00', TRUE), -- Lunedì
(2, '09:00:00', '18:00:00', TRUE), -- Martedì
(3, '09:00:00', '18:00:00', TRUE), -- Mercoledì
(4, '09:00:00', '18:00:00', TRUE), -- Giovedì
(5, '09:00:00', '18:00:00', TRUE); -- Venerdì
```

## Prossimi Passi

Dopo il setup:
1. ✅ Verifica che backend e frontend funzionino
2. ✅ Crea utente admin
3. ✅ Configura disponibilità orari
4. ✅ Aggiungi servizi offerti
5. ✅ Inizia a testare l'applicazione

Vedi [API.md](API.md) per documentazione API completa.
