using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure
{
    public class EventFeedbackRepository : IEventFeedbackRepository
    {
        private readonly DbContext _context;

        public EventFeedbackRepository(DbContext context) => _context = context;

        public async Task<IEnumerable<EventFeedback>> GetAllEventFeedbacks() => await _context.EventFeedbacks.ToListAsync();

        public async Task<EventFeedback?> GetEventFeedbackDetails(int eventFeedbackId) => await _context.EventFeedbacks
            .Include(f => f.Event)
            .Include(f => f.Employee)
            .FirstOrDefaultAsync(f => f.Id == eventFeedbackId);

        public async Task<EventFeedback> AddEventFeedback(EventFeedback eventFeedback)
        {
            ValidateRating(eventFeedback.Rating);
            await ValidateRelationships(eventFeedback);
            _context.EventFeedbacks.Add(eventFeedback);
            await _context.SaveChangesAsync();
            return eventFeedback;
        }

        public async Task<EventFeedback?> UpdateEventFeedback(int eventFeedbackId, EventFeedback eventFeedback)
        {
            var existing = await _context.EventFeedbacks.FirstOrDefaultAsync(f => f.Id == eventFeedbackId);
            if (existing == null) return null;
            ValidateRating(eventFeedback.Rating);
            await ValidateRelationships(eventFeedback);
            existing.EventId = eventFeedback.EventId;
            existing.EmployeeId = eventFeedback.EmployeeId;
            existing.Rating = eventFeedback.Rating;
            existing.Comments = eventFeedback.Comments;
            existing.SubmittedAt = eventFeedback.SubmittedAt;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteEventFeedback(int eventFeedbackId)
        {
            var feedback = await _context.EventFeedbacks.FirstOrDefaultAsync(f => f.Id == eventFeedbackId);
            if (feedback == null) return false;
            _context.EventFeedbacks.Remove(feedback);
            await _context.SaveChangesAsync();
            return true;
        }

        private static void ValidateRating(int rating)
        {
            if (rating < 1 || rating > 5)
                throw new ArgumentException("Rating must be between 1 and 5.");
        }

        private async Task ValidateRelationships(EventFeedback feedback)
        {
            if (!await _context.Events.AnyAsync(e => e.Id == feedback.EventId))
                throw new ArgumentException("Event does not exist.");
            if (!await _context.Employees.AnyAsync(e => e.Id == feedback.EmployeeId))
                throw new ArgumentException("Employee does not exist.");
        }
    }
}
