# Quick Start - Configurazione Immediata

## ⚡ Setup Rapido

### 1. Configura Credenziali MySQL OVH

Crea il file `Backend/.env` con le tue credenziali OVH:

```env
# MySQL OVH - INSERISCI LE TUE CREDENZIALI QUI
DB_HOST=51.68.xxx.xxx          # IP del tuo server MySQL OVH
DB_PORT=3306
DB_NAME=gestisci_appuntamenti  # Nome del tuo database
DB_USER=tuo_username           # Username MySQL
DB_PASSWORD=tua_password       # Password MySQL
DB_CHARSET=utf8mb4

# JWT - Genera una chiave segreta casuale
JWT_SECRET=GENERA_UNA_CHIAVE_SEGRETA_DI_ALMENO_32_CARATTERI_CASUALI_QUI

# Application
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=http://localhost:5000
FRONTEND_URL=http://localhost:5173
```

**⚠️ IMPORTANTE**:
- Sostituisci tutti i valori con le tue credenziali reali
- Per JWT_SECRET usa un generatore di password casuali (min 32 caratteri)
- Non committare mai questo file su Git!

### 2. Avvia Backend

```bash
cd Backend
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

✅ Il backend sarà su `http://localhost:5000`
✅ Swagger API docs: `http://localhost:5000/swagger`

### 3. Avvia Frontend

```bash
cd Frontend
npm install
npm run dev
```

✅ Il frontend sarà su `http://localhost:5173`

## 📊 Verifica Installazione

### Controlla Backend
1. Apri `http://localhost:5000/swagger`
2. Dovresti vedere l'interfaccia Swagger con le API

### Controlla Database
Connettiti al tuo MySQL OVH e verifica le tabelle:

```sql
USE gestisci_appuntamenti;
SHOW TABLES;
```

Dovresti vedere:
- Users
- Clients
- Services
- Appointments
- Availabilities
- Settings

### Controlla Frontend
1. Apri `http://localhost:5173`
2. Dovresti vedere la homepage dell'app

## 🎯 Prossimi Passi

### 1. Crea Utente Admin
Usa Swagger o un tool SQL per creare il primo utente:

```sql
-- Genera hash password con BCrypt online o da codice C#
-- Password: Admin123!
INSERT INTO Users (Email, PasswordHash, FullName, Role, IsDeleted, CreatedAt, UpdatedAt)
VALUES (
  'admin@example.com',
  '$2a$11$XxYyZz...', -- Inserisci hash BCrypt della password
  'Amministratore',
  'Admin',
  FALSE,
  NOW(),
  NOW()
);
```

### 2. Configura Disponibilità
```sql
INSERT INTO Availabilities (DayOfWeek, StartTime, EndTime, IsActive, CreatedAt, UpdatedAt) VALUES
(1, '09:00:00', '13:00:00', TRUE, NOW(), NOW()),
(1, '14:00:00', '18:00:00', TRUE, NOW(), NOW()),
(2, '09:00:00', '13:00:00', TRUE, NOW(), NOW()),
(2, '14:00:00', '18:00:00', TRUE, NOW(), NOW()),
(3, '09:00:00', '13:00:00', TRUE, NOW(), NOW()),
(3, '14:00:00', '18:00:00', TRUE, NOW(), NOW()),
(4, '09:00:00', '13:00:00', TRUE, NOW(), NOW()),
(4, '14:00:00', '18:00:00', TRUE, NOW(), NOW()),
(5, '09:00:00', '13:00:00', TRUE, NOW(), NOW()),
(5, '14:00:00', '18:00:00', TRUE, NOW(), NOW());
```

### 3. Aggiungi Servizi di Esempio
```sql
INSERT INTO Services (Name, Description, Price, DurationMinutes, Color, IsDeleted, CreatedAt, UpdatedAt) VALUES
('Consulenza Standard', 'Consulenza standard di 1 ora', 50.00, 60, '#4CAF50', FALSE, NOW(), NOW()),
('Consulenza Premium', 'Consulenza approfondita di 2 ore', 90.00, 120, '#2196F3', FALSE, NOW(), NOW()),
('Follow-up', 'Incontro di controllo breve', 30.00, 30, '#FF9800', FALSE, NOW(), NOW());
```

## ❗ Troubleshooting

### Errore: "Unable to connect to MySQL"
- Verifica IP server in `.env`
- Controlla che la porta 3306 sia aperta nel firewall OVH
- Testa credenziali con MySQL Workbench

### Errore: "dotnet ef not found"
```bash
dotnet tool install --global dotnet-ef
```

### Errore: "Port 5000 already in use"
Cambia porta in `Backend/appsettings.json` o `.env`:
```env
ASPNETCORE_URLS=http://localhost:5001
```

## 📚 Documentazione Completa

- [SETUP.md](docs/SETUP.md) - Guida setup dettagliata
- [ARCHITECTURE.md](docs/ARCHITECTURE.md) - Architettura sistema
- [DATABASE.md](docs/DATABASE.md) - Schema database
- [README.md](README.md) - Overview progetto

## 🆘 Supporto

Se riscontri problemi:
1. Controlla i log del backend
2. Verifica connessione database
3. Consulta la documentazione in `docs/`

---

**Buon lavoro! 🚀**
