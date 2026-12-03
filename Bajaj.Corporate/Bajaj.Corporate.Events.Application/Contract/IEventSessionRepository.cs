using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contract
{
    public interface IEventSessionRepository
    {
        Task<IEnumerable<EventSession>> GetAllEventSessions();
        Task<EventSession?> GetEventSessionDetails(int eventSessionId);
        Task<EventSession> AddEventSession(EventSession eventSession);
        Task<EventSession?> UpdateEventSession(int eventSessionId, EventSession eventSession);
        Task<bool> DeleteEventSession(int eventSessionId);
    }
}
