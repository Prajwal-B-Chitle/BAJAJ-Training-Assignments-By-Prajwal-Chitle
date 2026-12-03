using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure
{
    public class EventSessionRepository : IEventSessionRepository
    {
        private readonly DbContext _context;

        public EventSessionRepository(DbContext context) => _context = context;

        public async Task<IEnumerable<EventSession>> GetAllEventSessions() => await _context.EventSessions.ToListAsync();

        public async Task<EventSession?> GetEventSessionDetails(int eventSessionId) => await _context.EventSessions
            .Include(s => s.Event)
            .FirstOrDefaultAsync(s => s.Id == eventSessionId);

        public async Task<EventSession> AddEventSession(EventSession eventSession)
        {
            ValidateTimes(eventSession);
            await ValidateEvent(eventSession.EventId);
            _context.EventSessions.Add(eventSession);
            await _context.SaveChangesAsync();
            return eventSession;
        }

        public async Task<EventSession?> UpdateEventSession(int eventSessionId, EventSession eventSession)
        {
            var existing = await _context.EventSessions.FirstOrDefaultAsync(s => s.Id == eventSessionId);
            if (existing == null) return null;
            ValidateTimes(eventSession);
            await ValidateEvent(eventSession.EventId);
            existing.EventId = eventSession.EventId;
            existing.Title = eventSession.Title;
            existing.Description = eventSession.Description;
            existing.SpeakerName = eventSession.SpeakerName;
            existing.StartTime = eventSession.StartTime;
            existing.EndTime = eventSession.EndTime;
            existing.RoomOrTrack = eventSession.RoomOrTrack;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteEventSession(int eventSessionId)
        {
            var session = await _context.EventSessions.FirstOrDefaultAsync(s => s.Id == eventSessionId);
            if (session == null) return false;
            _context.EventSessions.Remove(session);
            await _context.SaveChangesAsync();
            return true;
        }

        private static void ValidateTimes(EventSession eventSession)
        {
            if (eventSession.EndTime <= eventSession.StartTime)
                throw new ArgumentException("Session end time must be after its start time.");
        }

        private async Task ValidateEvent(int eventId)
        {
            if (!await _context.Events.AnyAsync(e => e.Id == eventId))
                throw new ArgumentException("Event does not exist.");
        }
    }
}
