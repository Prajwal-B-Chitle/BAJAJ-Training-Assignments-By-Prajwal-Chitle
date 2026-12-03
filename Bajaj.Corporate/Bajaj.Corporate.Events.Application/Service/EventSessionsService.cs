using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Service
{
    public class EventSessionsService
    {
        private readonly IEventSessionRepository _eventSessionRepository;

        public EventSessionsService(IEventSessionRepository eventSessionRepository)
        {
            _eventSessionRepository = eventSessionRepository;
        }

        public async Task<IEnumerable<EventSession>> GetAllEventSessions()
        {
            return await _eventSessionRepository.GetAllEventSessions();
        }

        public async Task<EventSession?> GetEventSessionDetails(int eventSessionId)
        {
            return await _eventSessionRepository.GetEventSessionDetails(eventSessionId);
        }

        public async Task<EventSession> AddEventSession(EventSession eventSession)
        {
            return await _eventSessionRepository.AddEventSession(eventSession);
        }

        public async Task<EventSession?> UpdateEventSession(int eventSessionId, EventSession eventSession)
        {
            return await _eventSessionRepository.UpdateEventSession(eventSessionId, eventSession);
        }

        public async Task<bool> DeleteEventSession(int eventSessionId)
        {
            return await _eventSessionRepository.DeleteEventSession(eventSessionId);
        }
    }
}
