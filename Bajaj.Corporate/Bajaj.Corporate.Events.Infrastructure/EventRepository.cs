using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure
{
    public class EventRepository : IEventRepository
    {
        private readonly DbContext _context;

        public EventRepository(DbContext context) => _context = context;

        public async Task<IEnumerable<Event>> GetAllEvents() => await _context.Events.ToListAsync();

        public async Task<Event?> GetEventDetails(int eventId) => await _context.Events
            .Include(e => e.Organization)
            .Include(e => e.Category)
            .Include(e => e.Venue)
            .Include(e => e.Organizer)
            .Include(e => e.EventSessions)
            .Include(e => e.EventRegistrations)
            .Include(e => e.EventFeedbacks)
            .FirstOrDefaultAsync(e => e.Id == eventId);

        public async Task<Event> AddEvent(Event eventItem)
        {
            ValidateTimes(eventItem);
            await ValidateRelationships(eventItem);
            _context.Events.Add(eventItem);
            await _context.SaveChangesAsync();
            return eventItem;
        }

        public async Task<Event?> UpdateEvent(int eventId, Event eventItem)
        {
            var existing = await _context.Events.FirstOrDefaultAsync(e => e.Id == eventId);
            if (existing == null) return null;
            ValidateTimes(eventItem);
            await ValidateRelationships(eventItem);
            existing.OrganizationId = eventItem.OrganizationId;
            existing.CategoryId = eventItem.CategoryId;
            existing.VenueId = eventItem.VenueId;
            existing.OrganizerId = eventItem.OrganizerId;
            existing.Title = eventItem.Title;
            existing.Description = eventItem.Description;
            existing.BannerUrl = eventItem.BannerUrl;
            existing.StartDateTime = eventItem.StartDateTime;
            existing.EndDateTime = eventItem.EndDateTime;
            existing.RegistrationDeadline = eventItem.RegistrationDeadline;
            existing.MaxAttendees = eventItem.MaxAttendees;
            existing.Status = eventItem.Status;
            existing.IsMandatory = eventItem.IsMandatory;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteEvent(int eventId)
        {
            var eventItem = await _context.Events.FirstOrDefaultAsync(e => e.Id == eventId);
            if (eventItem == null) return false;
            _context.Events.Remove(eventItem);
            await _context.SaveChangesAsync();
            return true;
        }

        private void ValidateTimes(Event eventItem)
        {
            if (eventItem.EndDateTime <= eventItem.StartDateTime)
                throw new ArgumentException("Event end date and time must be after its start date and time.");
        }

        private async Task ValidateRelationships(Event eventItem)
        {
            if (!await _context.Organizations.AnyAsync(o => o.Id == eventItem.OrganizationId))
                throw new ArgumentException("Organization does not exist.");
            if (!await _context.EventCategories.AnyAsync(c => c.Id == eventItem.CategoryId && c.OrganizationId == eventItem.OrganizationId))
                throw new ArgumentException("Event category does not exist in the specified organization.");
            if (!await _context.Venues.AnyAsync(v => v.Id == eventItem.VenueId && v.OrganizationId == eventItem.OrganizationId))
                throw new ArgumentException("Venue does not exist in the specified organization.");
            if (!await _context.Employees.AnyAsync(e => e.Id == eventItem.OrganizerId && e.OrganizationId == eventItem.OrganizationId))
                throw new ArgumentException("Organizer does not exist in the specified organization.");
        }
    }
}
