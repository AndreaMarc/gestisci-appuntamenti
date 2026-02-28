-- Script Seed Dati Iniziali
-- Database: Appunpta
-- Data: 2024-11-23

USE Appunpta;

-- ============================================
-- 1. UTENTE AMMINISTRATORE
-- ============================================
-- Password: Admin123!
-- Hash generato con BCrypt (10 rounds)
INSERT INTO Users (Email, PasswordHash, FullName, Role, IsDeleted, CreatedAt, UpdatedAt)
VALUES (
    'admin@gestisciappuntamenti.it',
    '$2a$10$8K1p/9bJXXBPRk5xNx8Pk.VnvFhq4CqTqQX0QXF/s.4zN.0F1jyzi',
    'Amministratore Sistema',
    'Admin',
    FALSE,
    NOW(),
    NOW()
);

-- ============================================
-- 2. DISPONIBILITÀ ORARI SETTIMANALI
-- ============================================
-- Lunedì - Venerdì: 9:00-13:00 e 14:00-18:00
INSERT INTO Availabilities (DayOfWeek, StartTime, EndTime, IsActive, CreatedAt, UpdatedAt) VALUES
-- Lunedì
(1, '09:00:00', '13:00:00', TRUE, NOW(), NOW()),
(1, '14:00:00', '18:00:00', TRUE, NOW(), NOW()),
-- Martedì
(2, '09:00:00', '13:00:00', TRUE, NOW(), NOW()),
(2, '14:00:00', '18:00:00', TRUE, NOW(), NOW()),
-- Mercoledì
(3, '09:00:00', '13:00:00', TRUE, NOW(), NOW()),
(3, '14:00:00', '18:00:00', TRUE, NOW(), NOW()),
-- Giovedì
(4, '09:00:00', '13:00:00', TRUE, NOW(), NOW()),
(4, '14:00:00', '18:00:00', TRUE, NOW(), NOW()),
-- Venerdì
(5, '09:00:00', '13:00:00', TRUE, NOW(), NOW()),
(5, '14:00:00', '18:00:00', TRUE, NOW(), NOW());

-- ============================================
-- 3. SERVIZI OFFERTI
-- ============================================
INSERT INTO Services (Name, Description, Price, DurationMinutes, Color, IsDeleted, CreatedAt, UpdatedAt) VALUES
('Consulenza Standard', 'Consulenza professionale standard della durata di 1 ora', 50.00, 60, '#4CAF50', FALSE, NOW(), NOW()),
('Consulenza Premium', 'Consulenza approfondita e personalizzata di 2 ore', 90.00, 120, '#2196F3', FALSE, NOW(), NOW()),
('Follow-up', 'Incontro di controllo e verifica progressi (30 minuti)', 30.00, 30, '#FF9800', FALSE, NOW(), NOW()),
('Sessione Breve', 'Sessione rapida di 45 minuti', 40.00, 45, '#9C27B0', FALSE, NOW(), NOW()),
('Pacchetto Completo', 'Pacchetto completo con analisi approfondita (3 ore)', 120.00, 180, '#F44336', FALSE, NOW(), NOW());

-- ============================================
-- 4. CLIENTI DEMO
-- ============================================
INSERT INTO Clients (FullName, Email, Phone, Notes, IsDeleted, CreatedAt, UpdatedAt) VALUES
('Mario Rossi', 'mario.rossi@email.it', '+39 333 1234567', 'Cliente storico, preferisce appuntamenti mattutini', FALSE, NOW(), NOW()),
('Laura Bianchi', 'laura.bianchi@email.it', '+39 335 7654321', NULL, FALSE, NOW(), NOW()),
('Giuseppe Verdi', 'g.verdi@email.it', '+39 340 1112233', 'Richiede sempre conferma via SMS', FALSE, NOW(), NOW()),
('Anna Ferrari', 'anna.ferrari@email.it', '+39 348 9876543', NULL, FALSE, NOW(), NOW()),
('Marco Neri', 'marco.neri@email.it', '+39 333 5556677', 'Preferisce orari pomeridiani', FALSE, NOW(), NOW());

-- ============================================
-- 5. APPUNTAMENTI DEMO
-- ============================================
-- Appuntamenti di esempio per la settimana corrente
INSERT INTO Appointments (Title, StartDateTime, EndDateTime, Notes, Status, ClientId, ServiceId, IsDeleted, CreatedAt, UpdatedAt) VALUES
-- Lunedì prossimo
(
    'Consulenza con Mario Rossi',
    DATE_ADD(CURDATE(), INTERVAL (8 - WEEKDAY(CURDATE())) DAY) + INTERVAL 10 HOUR,
    DATE_ADD(CURDATE(), INTERVAL (8 - WEEKDAY(CURDATE())) DAY) + INTERVAL 11 HOUR,
    'Prima consulenza',
    'Confirmed',
    1,
    1,
    FALSE,
    NOW(),
    NOW()
),
-- Martedì prossimo
(
    'Follow-up Laura Bianchi',
    DATE_ADD(CURDATE(), INTERVAL (9 - WEEKDAY(CURDATE())) DAY) + INTERVAL 15 HOUR,
    DATE_ADD(CURDATE(), INTERVAL (9 - WEEKDAY(CURDATE())) DAY) + INTERVAL 15 HOUR + INTERVAL 30 MINUTE,
    'Verifica progressi',
    'Scheduled',
    2,
    3,
    FALSE,
    NOW(),
    NOW()
),
-- Mercoledì prossimo
(
    'Consulenza Premium Giuseppe Verdi',
    DATE_ADD(CURDATE(), INTERVAL (10 - WEEKDAY(CURDATE())) DAY) + INTERVAL 9 HOUR,
    DATE_ADD(CURDATE(), INTERVAL (10 - WEEKDAY(CURDATE())) DAY) + INTERVAL 11 HOUR,
    'Analisi approfondita',
    'Scheduled',
    3,
    2,
    FALSE,
    NOW(),
    NOW()
);

-- ============================================
-- 6. IMPOSTAZIONI APPLICAZIONE
-- ============================================
INSERT INTO Settings (`Key`, `Value`, CreatedAt, UpdatedAt) VALUES
('BusinessName', 'Il Mio Studio Professionale', NOW(), NOW()),
('BusinessAddress', 'Via Roma 123, 00100 Roma', NOW(), NOW()),
('BusinessPhone', '+39 06 12345678', NOW(), NOW()),
('BusinessEmail', 'info@miostudio.it', NOW(), NOW()),
('BusinessWebsite', 'https://www.miostudio.it', NOW(), NOW()),
('AppointmentDuration', '60', NOW(), NOW()),
('TimeZone', 'Europe/Rome', NOW(), NOW()),
('WorkingDaysStart', '1', NOW(), NOW()),
('WorkingDaysEnd', '5', NOW(), NOW()),
('WorkingHoursStart', '09:00', NOW(), NOW()),
('WorkingHoursEnd', '18:00', NOW(), NOW()),
('LunchBreakStart', '13:00', NOW(), NOW()),
('LunchBreakEnd', '14:00', NOW(), NOW()),
('BookingAdvanceDays', '30', NOW(), NOW()),
('CancellationHours', '24', NOW(), NOW()),
('EmailNotifications', 'true', NOW(), NOW()),
('SMSNotifications', 'false', NOW(), NOW()),
('Currency', 'EUR', NOW(), NOW()),
('DateFormat', 'dd/MM/yyyy', NOW(), NOW()),
('TimeFormat', 'HH:mm', NOW(), NOW());

-- ============================================
-- VERIFICA DATI INSERITI
-- ============================================
SELECT 'Users' AS Tabella, COUNT(*) AS Record FROM Users
UNION ALL
SELECT 'Clients', COUNT(*) FROM Clients
UNION ALL
SELECT 'Services', COUNT(*) FROM Services
UNION ALL
SELECT 'Appointments', COUNT(*) FROM Appointments
UNION ALL
SELECT 'Availabilities', COUNT(*) FROM Availabilities
UNION ALL
SELECT 'Settings', COUNT(*) FROM Settings;

-- ============================================
-- CREDENZIALI ACCESSO
-- ============================================
SELECT
    '========================================' AS Info
UNION ALL
SELECT 'CREDENZIALI ACCESSO AMMINISTRATORE'
UNION ALL
SELECT '========================================'
UNION ALL
SELECT CONCAT('Email: ', Email) FROM Users WHERE Role = 'Admin' LIMIT 1
UNION ALL
SELECT 'Password: Admin123!'
UNION ALL
SELECT '========================================';
