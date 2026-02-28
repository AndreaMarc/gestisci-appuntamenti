using Xunit;
using Moq;
using Microsoft.EntityFrameworkCore;
using Backend.Services;
using Backend.DTOs;
using Backend.Models;
using Backend.Configuration;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace Backend.Tests.Services
{
    public class PublicAppointmentServiceTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new ApplicationDbContext(options);

            // Seed initial data
            context.Services.Add(new Service
            {
                Id = 1,
                Name = "Test Service",
                Description = "Test",
                Price = 50.00m,
                DurationMinutes = 60,
                Color = "#4CAF50",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            context.SaveChanges();

            return context;
        }

        [Fact]
        public async Task RequestAppointment_WithNewClient_CreatesClientAndAppointment()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var service = new PublicAppointmentService(context);

            var request = new PublicAppointmentRequestDto
            {
                FullName = "Test Cliente",
                Email = "test@example.com",
                Phone = "+39 333 1234567",
                PreferredDateTime = DateTime.Now.AddDays(2),
                ProblemType = "Test Problem",
                Notes = "Test notes"
            };

            // Act
            var result = await service.RequestAppointmentAsync(request);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.ConfirmationCode);
            Assert.True(result.AppointmentId > 0);

            var client = await context.Clients.FirstOrDefaultAsync(c => c.Email == request.Email);
            Assert.NotNull(client);
            Assert.Equal(request.FullName, client.FullName);

            var appointment = await context.Appointments.FindAsync(result.AppointmentId);
            Assert.NotNull(appointment);
            Assert.Equal("Pending", appointment.Status);
            Assert.Equal(request.ProblemType, appointment.ProblemType);
        }

        [Fact]
        public async Task RequestAppointment_WithExistingClient_UsesExistingClient()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var existingClient = new Client
            {
                FullName = "Existing Client",
                Email = "existing@example.com",
                Phone = "+39 333 9999999",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.Clients.Add(existingClient);
            await context.SaveChangesAsync();

            var service = new PublicAppointmentService(context);

            var request = new PublicAppointmentRequestDto
            {
                FullName = "Existing Client",
                Email = "existing@example.com",
                Phone = "+39 333 9999999",
                PreferredDateTime = DateTime.Now.AddDays(3),
                ProblemType = "Second Request",
                Notes = "Second appointment"
            };

            // Act
            var result = await service.RequestAppointmentAsync(request);

            // Assert
            Assert.True(result.Success);

            var clientsCount = await context.Clients.CountAsync(c => c.Email == request.Email);
            Assert.Equal(1, clientsCount); // Should not create duplicate client

            var appointment = await context.Appointments.FindAsync(result.AppointmentId);
            Assert.Equal(existingClient.Id, appointment.ClientId);
        }

        [Fact]
        public async Task RequestAppointment_WithConflictingTime_ReturnsFalse()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var client = new Client
            {
                FullName = "Test Client",
                Email = "test@conflict.com",
                Phone = "+39 333 1111111",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.Clients.Add(client);
            await context.SaveChangesAsync();

            var conflictTime = DateTime.Now.AddDays(5).Date.AddHours(14);
            var existingAppointment = new Appointment
            {
                ClientId = client.Id,
                ServiceId = 1,
                Title = "Existing",
                StartDateTime = conflictTime,
                EndDateTime = conflictTime.AddHours(1),
                Status = "Confirmed",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.Appointments.Add(existingAppointment);
            await context.SaveChangesAsync();

            var service = new PublicAppointmentService(context);

            var request = new PublicAppointmentRequestDto
            {
                FullName = "Another Client",
                Email = "another@example.com",
                Phone = "+39 333 2222222",
                PreferredDateTime = conflictTime.AddMinutes(30), // Conflicts
                ProblemType = "Conflict Test",
                Notes = ""
            };

            // Act
            var result = await service.RequestAppointmentAsync(request);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("occupato", result.Message.ToLower());
        }

        [Fact]
        public void RequestAppointment_GeneratesCorrectConfirmationCode()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var service = new PublicAppointmentService(context);

            // Act
            var request = new PublicAppointmentRequestDto
            {
                FullName = "Code Test",
                Email = "code@test.com",
                Phone = "+39 333 3333333",
                PreferredDateTime = DateTime.Now.AddDays(10),
                ProblemType = "Code generation test",
                Notes = ""
            };

            var result = service.RequestAppointmentAsync(request).Result;

            // Assert
            Assert.True(result.Success);
            Assert.Matches(@"^APP-\d{6}$", result.ConfirmationCode);
        }
    }
}
