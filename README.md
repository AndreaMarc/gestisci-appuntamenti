# Gestione Appuntamenti - Libero Professionista

Sistema completo per la gestione degli appuntamenti di un libero professionista.

## 🎯 Stack Tecnologico

- **Frontend**: React 18 + TypeScript + Vite
- **Backend**: ASP.NET Core 8.0 + C#
- **Database**: MySQL 8.0+ (OVH remoto)
- **ORM**: Entity Framework Core con Pomelo MySQL
- **Autenticazione**: JWT (JSON Web Tokens)
- **Hosting**: OVH VPS/Cloud

## 📁 Struttura Progetto

```
gestisci-appuntamenti/
├── Frontend/               # React + TypeScript frontend
│   ├── src/
│   │   ├── components/    # Componenti React riutilizzabili
│   │   ├── pages/         # Pagine dell'applicazione
│   │   ├── services/      # API services
│   │   ├── hooks/         # Custom React hooks
│   │   └── styles/        # CSS styles
│   └── package.json
├── Backend/               # ASP.NET Core backend
│   ├── Controllers/       # API Controllers
│   ├── Services/          # Business logic
│   ├── Models/            # Database entities
│   ├── DTOs/              # Data Transfer Objects
│   ├── Repositories/      # Data access layer
│   ├── Configuration/     # Database config
│   └── Backend.csproj
├── Database/
│   ├── Migrations/        # EF Core migrations
│   └── Seeds/             # Data seeding scripts
├── Tests/                 # Unit e integration tests
└── docs/                  # Documentazione
```

## 🚀 Funzionalità Principali

### ✅ Gestione Appuntamenti
- Calendario visuale con vista giornaliera/settimanale/mensile
- Creazione, modifica, cancellazione appuntamenti
- Stati appuntamento: Programmato, Confermato, Completato, Cancellato
- Note e dettagli per ogni appuntamento

### 👥 Gestione Clienti
- Anagrafica clienti completa
- Storico appuntamenti per cliente
- Note e preferenze

### 💼 Gestione Servizi
- Catalogo servizi offerti
- Durata e prezzo per servizio
- Colori personalizzati per calendario

### ⏰ Disponibilità
- Configurazione orari settimanali
- Blocchi orari disponibili/non disponibili

### ⚙️ Impostazioni
- Configurazioni personalizzabili
- Gestione profilo professionista

## 🔧 Setup Iniziale

### 1. Prerequisiti
- .NET 8.0 SDK
- Node.js 20+
- MySQL 8.0+ (server OVH remoto)

### 2. Configurazione Database MySQL OVH

Crea un file `.env` nella cartella `Backend/`:

```env
DB_HOST=xxx.xxx.xxx.xxx
DB_PORT=3306
DB_NAME=gestisci_appuntamenti
DB_USER=your_username
DB_PASSWORD=your_password
DB_CHARSET=utf8mb4
JWT_SECRET=your-secret-key-min-32-characters-long
```

### 3. Backend Setup

```bash
cd Backend
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Il backend sarà disponibile su `http://localhost:5000`
Swagger UI: `http://localhost:5000/swagger`

### 4. Frontend Setup

```bash
cd Frontend
npm install
npm run dev
```

Il frontend sarà disponibile su `http://localhost:5173`

## 📊 Schema Database

### Tabelle Principali

- **Users**: Utenti del sistema (libero professionista)
- **Clients**: Clienti
- **Services**: Servizi offerti
- **Appointments**: Appuntamenti
- **Availabilities**: Disponibilità orari settimanali
- **Settings**: Impostazioni applicazione

Vedi `docs/DATABASE.md` per dettagli completi dello schema.

## 🔐 Autenticazione

Sistema JWT con:
- Login utente
- Token refresh
- Protezione routes frontend
- Autorizzazione API backend

## 📖 Documentazione

- [Setup Guide](docs/SETUP.md) - Guida setup completa
- [Architecture](docs/ARCHITECTURE.md) - Architettura sistema
- [API Documentation](docs/API.md) - Documentazione API
- [Database Schema](docs/DATABASE.md) - Schema database MySQL

## 🧪 Testing

```bash
# Backend tests
cd Tests/Backend.UnitTests
dotnet test

# Frontend tests
cd Frontend
npm test
```

## 🚀 Deployment

Vedi `docs/DEPLOYMENT.md` per istruzioni deployment su OVH.

## 📝 License

MIT License - Usa e modifica liberamente per i tuoi progetti!

---

**Versione**: 1.0.0
**Data**: Novembre 2024
**Stack**: React + TypeScript + ASP.NET Core + MySQL OVH
