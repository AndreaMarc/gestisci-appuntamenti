using Backend.Configuration;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend;

public static class SeedDatabase
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        Console.WriteLine("🌱 Inizio seeding database...");

        // Verifica se ci sono già dati
        if (await context.Users.AnyAsync())
        {
            Console.WriteLine("⚠️  Database già popolato. Skip seeding.");
            return;
        }

        // 1. UTENTE AMMINISTRATORE
        Console.WriteLine("👤 Creazione utente amministratore...");
        var admin = new User
        {
            Email = "admin@gestisciappuntamenti.it",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            FullName = "Amministratore Sistema",
            Role = "Admin",
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        context.Users.Add(admin);

        // 2. DISPONIBILITÀ ORARI SETTIMANALI (Lun-Ven 9-18)
        Console.WriteLine("📅 Creazione disponibilità orari...");
        var availabilities = new List<Availability>();
        for (int day = 1; day <= 5; day++) // Lunedì-Venerdì
        {
            availabilities.Add(new Availability
            {
                DayOfWeek = day,
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(13, 0, 0),
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            availabilities.Add(new Availability
            {
                DayOfWeek = day,
                StartTime = new TimeSpan(14, 0, 0),
                EndTime = new TimeSpan(18, 0, 0),
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }
        context.Availabilities.AddRange(availabilities);

        // 3. SERVIZI OFFERTI
        Console.WriteLine("💼 Creazione servizi...");
        var services = new List<Service>
        {
            new Service
            {
                Name = "Consulenza Standard",
                Description = "Consulenza professionale standard della durata di 1 ora",
                Price = 50.00m,
                DurationMinutes = 60,
                Color = "#4CAF50",
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Service
            {
                Name = "Consulenza Premium",
                Description = "Consulenza approfondita e personalizzata di 2 ore",
                Price = 90.00m,
                DurationMinutes = 120,
                Color = "#2196F3",
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Service
            {
                Name = "Follow-up",
                Description = "Incontro di controllo e verifica progressi (30 minuti)",
                Price = 30.00m,
                DurationMinutes = 30,
                Color = "#FF9800",
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Service
            {
                Name = "Sessione Breve",
                Description = "Sessione rapida di 45 minuti",
                Price = 40.00m,
                DurationMinutes = 45,
                Color = "#9C27B0",
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Service
            {
                Name = "Pacchetto Completo",
                Description = "Pacchetto completo con analisi approfondita (3 ore)",
                Price = 120.00m,
                DurationMinutes = 180,
                Color = "#F44336",
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        context.Services.AddRange(services);

        // 4. CLIENTI DEMO
        Console.WriteLine("👥 Creazione clienti demo...");
        var clients = new List<Client>
        {
            new Client
            {
                FullName = "Mario Rossi",
                Email = "mario.rossi@email.it",
                Phone = "+39 333 1234567",
                Notes = "Cliente storico, preferisce appuntamenti mattutini",
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Client
            {
                FullName = "Laura Bianchi",
                Email = "laura.bianchi@email.it",
                Phone = "+39 335 7654321",
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Client
            {
                FullName = "Giuseppe Verdi",
                Email = "g.verdi@email.it",
                Phone = "+39 340 1112233",
                Notes = "Richiede sempre conferma via SMS",
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Client
            {
                FullName = "Anna Ferrari",
                Email = "anna.ferrari@email.it",
                Phone = "+39 348 9876543",
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Client
            {
                FullName = "Marco Neri",
                Email = "marco.neri@email.it",
                Phone = "+39 333 5556677",
                Notes = "Preferisce orari pomeridiani",
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        context.Clients.AddRange(clients);

        // 5. IMPOSTAZIONI APPLICAZIONE
        Console.WriteLine("⚙️  Creazione impostazioni...");
        var settings = new List<Setting>
        {
            new Setting { Key = "BusinessName", Value = "Il Mio Studio Professionale", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Setting { Key = "BusinessAddress", Value = "Via Roma 123, 00100 Roma", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Setting { Key = "BusinessPhone", Value = "+39 06 12345678", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Setting { Key = "BusinessEmail", Value = "info@miostudio.it", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Setting { Key = "BusinessWebsite", Value = "https://www.miostudio.it", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Setting { Key = "AppointmentDuration", Value = "60", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Setting { Key = "TimeZone", Value = "Europe/Rome", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Setting { Key = "Currency", Value = "EUR", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };
        context.Settings.AddRange(settings);

        // Salva tutto
        await context.SaveChangesAsync();

        // 6. APPUNTAMENTI DEMO (dopo aver salvato clients e services per ottenere gli ID)
        Console.WriteLine("📆 Creazione appuntamenti demo...");

        var nextMonday = DateTime.Today.AddDays((8 - (int)DateTime.Today.DayOfWeek) % 7);

        var appointments = new List<Appointment>
        {
            new Appointment
            {
                Title = "Consulenza con Mario Rossi",
                StartDateTime = nextMonday.AddHours(10),
                EndDateTime = nextMonday.AddHours(11),
                Notes = "Prima consulenza",
                Status = "Confirmed",
                ClientId = clients[0].Id,
                ServiceId = services[0].Id,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Appointment
            {
                Title = "Follow-up Laura Bianchi",
                StartDateTime = nextMonday.AddDays(1).AddHours(15),
                EndDateTime = nextMonday.AddDays(1).AddHours(15).AddMinutes(30),
                Notes = "Verifica progressi",
                Status = "Scheduled",
                ClientId = clients[1].Id,
                ServiceId = services[2].Id,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Appointment
            {
                Title = "Consulenza Premium Giuseppe Verdi",
                StartDateTime = nextMonday.AddDays(2).AddHours(9),
                EndDateTime = nextMonday.AddDays(2).AddHours(11),
                Notes = "Analisi approfondita",
                Status = "Scheduled",
                ClientId = clients[2].Id,
                ServiceId = services[1].Id,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        context.Appointments.AddRange(appointments);
        await context.SaveChangesAsync();

        Console.WriteLine("✅ Seeding completato con successo!");
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("CREDENZIALI AMMINISTRATORE");
        Console.WriteLine("========================================");
        Console.WriteLine($"Email: {admin.Email}");
        Console.WriteLine("Password: Admin123!");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine($"📊 Riepilogo dati creati:");
        Console.WriteLine($"   - {await context.Users.CountAsync()} utente");
        Console.WriteLine($"   - {await context.Clients.CountAsync()} clienti");
        Console.WriteLine($"   - {await context.Services.CountAsync()} servizi");
        Console.WriteLine($"   - {await context.Appointments.CountAsync()} appuntamenti");
        Console.WriteLine($"   - {await context.Availabilities.CountAsync()} slot disponibilità");
        Console.WriteLine($"   - {await context.Settings.CountAsync()} impostazioni");
    }
}
