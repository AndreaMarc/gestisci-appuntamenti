# Esempi Pratici di Uso degli Agenti

Questa guida mostra esempi concreti di come interagire con gli agenti.

## Esempio 1: Iniziare un Nuovo Progetto E-Commerce

### Step 1: Inizializzazione
```
User: Voglio iniziare un progetto e-commerce con React frontend e .NET backend

project-initializer risponde:
- Nome progetto? [ShopApp]
- Stack: React + TypeScript + .NET 8 + SQL Server
- Inizializzo git? [si]

[Crea struttura completa]
✓ Progetto ShopApp inizializzato!
✓ Documentazione base creata in docs/
```

### Step 2: Database Schema
```
User: db-manager, crea lo schema per prodotti, categorie, carrello e ordini

db-manager:
[Analizza requisiti]
[Crea models: Product, Category, Cart, CartItem, Order, OrderItem, User]
[Genera migrazioni con relazioni]
[Applica al database locale]
✓ Schema creato con 7 tabelle
→ Notifica demo-data-populator

demo-data-populator:
[Genera 5 categorie, 50 prodotti, 10 utenti con ordini]
✓ Database popolato con dati realistici
✓ Admin: admin@shop.com / Admin123!
```

### Step 3: Backend API
```
User: be-creator, crea API CRUD per prodotti con filtri e paginazione

be-creator:
[Crea ProductController con endpoints:]
- GET /api/products (con filtri categoria, prezzo, search)
- GET /api/products/:id
- POST /api/products (admin only)
- PUT /api/products/:id (admin only)
- DELETE /api/products/:id (admin only)

[Crea ProductService con business logic]
[Configura autorizzazione role-based]
[Aggiunge validazione input]
✓ API prodotti pronta
→ Notifica unittest-creator

unittest-creator:
[Crea test per ProductController]
[Crea test per ProductService]
✓ Coverage: 87%
```

### Step 4: Frontend Catalogo
```
User: fe-creator, crea pagina catalogo prodotti con filtri e grid responsive

fe-creator:
[Crea ProductCatalog component]
[Crea ProductCard component]
[Crea CategoryFilter component]
[Crea SearchBar component]
[Implementa chiamate API]
[Styling con CSS modules]
[Aggiunge loading e error states]
✓ Catalogo prodotti completato
→ Crea placeholder test
```

### Step 5: Aggiungere Feature al Carrello
```
User: fe-editor, aggiungi pulsante "Add to Cart" su ogni ProductCard

fe-editor:
[Legge ProductCard.tsx]
[Aggiunge button con onClick handler]
[Integra con CartContext]
[Aggiunge animazione feedback]
[Aggiorna styling]
✓ Feature aggiunta
→ Notifica unittest-creator per aggiornare test
```

---

## Esempio 2: Fix Bug Complesso

### Scenario
```
User: I test integration per OrderController stanno fallendo con 500 error
```

### error-planner Interviene
```
error-planner:
[Legge stack trace]
[Identifica: NullReferenceException in OrderService.CalculateTotal()]

# Error Analysis Report

## Root Cause
OrderItem.Product può essere null quando eager loading non configurato

## Resolution Plan

### Step 1: Fix OrderService (Priority: P0)
Assigned to: be-creator
- Aggiungere .Include(oi => oi.Product) nella query
- Aggiungere null check per sicurezza
- Time: 15 min

### Step 2: Update Integration Test
Assigned to: unittest-creator  
- Aggiungere test case con prodotto null
- Verificare error handling
- Time: 10 min

### Step 3: Documentation
Assigned to: documentation-updater
- Documentare eager loading requirements
- Aggiungere a troubleshooting guide
- Time: 5 min

## Execution

be-creator:
[Modifica OrderService.GetOrderAsync()]
[Aggiunge Include per navigation properties]
[Aggiunge null check con appropriate exception]
✓ Fix applicato

unittest-creator:
[Aggiorna test con nuovo scenario]
[Verifica che tutti i test passano]
✓ Test coverage: 89%

documentation-updater:
[Aggiorna docs/troubleshooting.md]
[Aggiunge sezione su eager loading]
✓ Docs aggiornate

error-planner:
✓ Bug risolto completamente!
✓ No regression found
```

---

## Esempio 3: Refactoring Componente Frontend

### Scenario
```
User: La UserDashboard è diventata troppo grande (800 righe). 
      fe-editor, puoi refactorizzarla in componenti più piccoli?
```

### fe-editor Interviene
```
fe-editor:
[Legge UserDashboard.tsx completamente]
[Identifica sezioni logiche:]
- Header con stats utente
- Lista ordini recenti
- Grafici analytics
- Profile settings form

[Piano refactoring:]
1. Estrae DashboardHeader component
2. Estrae RecentOrdersList component  
3. Estrae AnalyticsCharts component
4. Estrae ProfileSettings component
5. UserDashboard diventa composition component

[Esecuzione:]
✓ Creato DashboardHeader (80 righe)
✓ Creato RecentOrdersList (120 righe)
✓ Creato AnalyticsCharts (150 righe)
✓ Creato ProfileSettings (180 righe)
✓ Refactored UserDashboard (100 righe)

[Mantiene API pubblica uguale]
[Aggiorna imports]
[Verifica che tutto funzioni]

→ Notifica unittest-creator

unittest-creator:
[Aggiorna test per nuovi componenti]
[Verifica test esistenti ancora passano]
✓ Tutti i test passano

fe-editor:
✓ Refactoring completato!
✓ Codice più manutenibile
✓ No breaking changes
```

---

## Esempio 4: Aggiungere Autenticazione JWT

### Step 1: Backend
```
User: be-creator, implementa autenticazione JWT con login e registrazione

be-creator:
[Crea AuthController con endpoints:]
- POST /api/auth/register
- POST /api/auth/login
- POST /api/auth/refresh-token

[Crea AuthService con:]
- Hashing password (BCrypt)
- Generazione JWT tokens
- Validazione refresh tokens

[Configura middleware JWT]
[Aggiunge [Authorize] attributes ai controller]
✓ Autenticazione implementata
```

### Step 2: Frontend
```
User: fe-creator, crea pagine login e registrazione con gestione token

fe-creator:
[Crea LoginPage component]
[Crea RegisterPage component]
[Crea AuthContext per gestione stato]
[Implementa interceptor axios per aggiungere token]
[Aggiunge refresh token logic]
[Crea ProtectedRoute component]
✓ Auth frontend completato
```

### Step 3: Testing
```
unittest-creator automaticamente:
[Crea test AuthController:]
- RegisterUser_ValidData_ReturnsToken()
- Login_ValidCredentials_ReturnsToken()
- Login_InvalidCredentials_Returns401()
- RefreshToken_ValidToken_ReturnsNewToken()

[Crea test frontend:]
- LoginPage submits correctly
- AuthContext maintains state
- ProtectedRoute redirects when unauthenticated

✓ Test coverage: 91%
```

---

## Esempio 5: Pipeline Completa Feature

### User Story
```
User: Voglio aggiungere sistema di recensioni prodotti.
      Gli utenti possono lasciare voto (1-5 stelle) e commento.
```

### Orchestrazione Completa

#### 1️⃣ db-manager
```
[Crea tabella ProductReviews:]
- Id, ProductId, UserId, Rating, Comment, CreatedAt
[Aggiunge relazioni e indici]
[Crea migrazione]
✓ Schema pronto
```

#### 2️⃣ demo-data-populator
```
[Genera 200 recensioni random:]
- Distribuzione realistica rating (50% 4-5 stelle)
- Commenti vari con Faker
✓ Dati demo inseriti
```

#### 3️⃣ be-creator
```
[Crea ReviewController:]
- GET /api/products/:id/reviews (con pagination)
- POST /api/products/:id/reviews (autenticato)
- PUT /api/reviews/:id (solo autore)
- DELETE /api/reviews/:id (autore o admin)

[Crea ReviewService:]
- Validazione rating 1-5
- Calcolo rating medio prodotto
- Business rules (1 review per utente per prodotto)
✓ API recensioni pronta
```

#### 4️⃣ fe-creator
```
[Crea ReviewList component:]
- Mostra recensioni con pagination
- Filtri (rating, più recenti)
- Stars display

[Crea ReviewForm component:]
- Star rating input
- Textarea commento
- Submit validation

[Crea ProductReviews component:]
- Composizione ReviewList + ReviewForm
- Gestione stati
✓ UI recensioni completa
```

#### 5️⃣ unittest-creator
```
[Crea test completi:]
- Backend unit tests (ReviewService)
- Backend integration tests (ReviewController)
- Frontend component tests
- E2E test (utente lascia recensione completa)
✓ Coverage: 88%
```

#### 6️⃣ documentation-updater
```
[Aggiorna documentazione:]
- API.md con nuovi endpoints recensioni
- README.md con feature recensioni
- CHANGELOG.md con v1.3.0
- Database schema con nuova tabella
✓ Docs aggiornate
```

### Risultato
```
✓ Feature recensioni completata in workflow automatizzato
✓ Database ✓ Backend ✓ Frontend ✓ Tests ✓ Docs
✓ Pronta per deploy!
```

---

## Tips & Tricks

### 💡 Suggerimento 1: Menziona l'agente esplicitamente
```
❌ "Crea una pagina login"
✅ "fe-creator, crea una pagina login"

Risultato: Claude Code capisce subito quale agente usare
```

### 💡 Suggerimento 2: Workflow step-by-step
```
✅ "Prima db-manager crea tabella Reviews, 
    poi be-creator crea API,
    poi fe-creator crea UI,
    infine unittest-creator testa tutto"

Risultato: Esecuzione ordinata e logica
```

### 💡 Suggerimento 3: Usa error-planner per analisi
```
✅ "error-planner, analizza perché ProductService.GetAll() è lento"

Risultato: Analisi profonda + piano ottimizzazione
```

### 💡 Suggerimento 4: Documentazione automatica
```
✅ Dopo ogni modifica significativa, gli agenti invocano 
    automaticamente documentation-updater

Risultato: Docs sempre aggiornate senza sforzo
```

---

## Anti-Patterns da Evitare

### ❌ Non saltare i test
```
Sbagliato: "fe-creator, crea componente ma salta i test"
Giusto: Lascia che unittest-creator faccia il suo lavoro
```

### ❌ Non modificare direttamente migrazioni applicate
```
Sbagliato: "db-manager, modifica la migrazione 20240115_CreateUsers"
Giusto: "db-manager, crea nuova migrazione per aggiungere colonna"
```

### ❌ Non mescolare responsabilità
```
Sbagliato: "fe-creator, crea componente E la sua API backend"
Giusto: fe-creator → UI, be-creator → API (separati)
```
