using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure
{
    public class EventRegistrationRepository : IEventRegistrationRepository
    {
        private readonly DbContext _context;

        public EventRegistrationRepository(DbContext context) => _context = context;

        public async Task<IEnumerable<EventRegistration>> GetAllEventRegistrations() => await _context.EventRegistrations.ToListAsync();

        public async Task<EventRegistration?> GetEventRegistrationDetails(int eventRegistrationId) => await _context.EventRegistrations
            .Include(r => r.Event)
            .Include(r => r.Employee)
            .FirstOrDefaultAsync(r => r.Id == eventRegistrationId);

        public async Task<EventRegistration> AddEventRegistration(EventRegistration eventRegistration)
        {
            await ValidateRelationships(eventRegistration);
            await ValidateQrCodeToken(eventRegistration.QrCodeToken);
            _context.EventRegistrations.Add(eventRegistration);
            await _context.SaveChangesAsync();
            return eventRegistration;
        }

        public async Task<EventRegistration?> UpdateEventRegistration(int eventRegistrationId, EventRegistration eventRegistration)
        {
            var existing = await _context.EventRegistrations.FirstOrDefaultAsync(r => r.Id == eventRegistrationId);
            if (existing == null) return null;
            await ValidateRelationships(eventRegistration);
            await ValidateQrCodeToken(eventRegistration.QrCodeToken, eventRegistrationId);
            existing.EventId = eventRegistration.EventId;
            existing.EmployeeId = eventRegistration.EmployeeId;
            existing.RegisteredAt = eventRegistration.RegisteredAt;
            existing.Status = eventRegistration.Status;
            existing.CheckInTime = eventRegistration.CheckInTime;
            existing.QrCodeToken = eventRegistration.QrCodeToken;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteEventRegistration(int eventRegistrationId)
        {
            var registration = await _context.EventRegistrations.FirstOrDefaultAsync(r => r.Id == eventRegistrationId);
            if (registration == null) return false;
            _context.EventRegistrations.Remove(registration);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task ValidateRelationships(EventRegistration registration)
        {
            if (!await _context.Events.AnyAsync(e => e.Id == registration.EventId))
                throw new ArgumentException("Event does not exist.");
            if (!await _context.Employees.AnyAsync(e => e.Id == registration.EmployeeId))
                throw new ArgumentException("Employee does not exist.");
        }

        private async Task ValidateQrCodeToken(string? qrCodeToken, int? eventRegistrationId = null)
        {
            if (qrCodeToken != null && await _context.EventRegistrations.AnyAsync(r => r.Id != eventRegistrationId && r.QrCodeToken == qrCodeToken))
                throw new ArgumentException("An event registration with this QR code token already exists.");
        }
    }
}
