using Backend.Configuration;
using Backend.DTOs;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Backend.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        try
        {
            // Cerca prima tra gli utenti (Admin)
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email && !u.IsDeleted);

            if (user != null)
            {
                // Verifica password per utente admin
                if (VerifyPassword(request.Password, user.PasswordHash))
                {
                    var token = GenerateJwtToken(user.Id, user.Email, user.Role);
                    return new AuthResponseDto
                    {
                        Success = true,
                        Message = "Login effettuato con successo",
                        Token = token,
                        User = new UserDto
                        {
                            Id = user.Id,
                            FullName = user.FullName,
                            Email = user.Email,
                            Role = user.Role
                        }
                    };
                }
            }

            // Se non trovato tra admin, cerca tra i clienti
            var client = await _context.Clients
                .FirstOrDefaultAsync(c => c.Email == request.Email && !c.IsDeleted);

            if (client != null && !string.IsNullOrEmpty(client.PasswordHash))
            {
                // Verifica password per cliente
                if (VerifyPassword(request.Password, client.PasswordHash))
                {
                    var token = GenerateJwtToken(client.Id, client.Email, "Client", client.Id);
                    return new AuthResponseDto
                    {
                        Success = true,
                        Message = "Login effettuato con successo",
                        Token = token,
                        User = new UserDto
                        {
                            Id = client.Id,
                            FullName = client.FullName,
                            Email = client.Email,
                            Role = "Client",
                            ClientId = client.Id
                        }
                    };
                }
            }

            return new AuthResponseDto
            {
                Success = false,
                Message = "Email o password non corretti"
            };
        }
        catch (Exception ex)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = $"Errore durante il login: {ex.Message}"
            };
        }
    }

    public async Task<AuthResponseDto> RegisterClientAsync(RegisterRequestDto request)
    {
        try
        {
            // Verifica se email esiste già
            var existingUser = await _context.Users
                .AnyAsync(u => u.Email == request.Email && !u.IsDeleted);

            var existingClient = await _context.Clients
                .AnyAsync(c => c.Email == request.Email && !c.IsDeleted);

            if (existingUser || existingClient)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Email già registrata"
                };
            }

            // Crea nuovo cliente
            var passwordHash = HashPassword(request.Password);
            var client = new Client
            {
                FullName = request.FullName,
                Email = request.Email,
                Phone = request.Phone,
                PasswordHash = passwordHash,
                Notes = "Cliente registrato tramite app",
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(client.Id, client.Email, "Client", client.Id);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Registrazione completata con successo",
                Token = token,
                User = new UserDto
                {
                    Id = client.Id,
                    FullName = client.FullName,
                    Email = client.Email,
                    Role = "Client",
                    ClientId = client.Id
                }
            };
        }
        catch (Exception ex)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = $"Errore durante la registrazione: {ex.Message}"
            };
        }
    }

    public string GenerateJwtToken(int userId, string email, string role, int? clientId = null)
    {
        var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
            ?? _configuration["Jwt:SecretKey"]
            ?? throw new Exception("JWT_SECRET non configurato");

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role)
        };

        if (clientId.HasValue)
        {
            claims.Add(new Claim("ClientId", clientId.Value.ToString()));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddDays(7);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }

    private bool VerifyPassword(string password, string hash)
    {
        var passwordHash = HashPassword(password);
        return passwordHash == hash;
    }
}
