using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Service
{
    public class EventsService
    {
        private readonly IEventRepository _eventRepository;

        public EventsService(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public async Task<IEnumerable<Event>> GetAllEvents()
        {
            return await _eventRepository.GetAllEvents();
        }

        public async Task<Event?> GetEventDetails(int eventId)
        {
            return await _eventRepository.GetEventDetails(eventId);
        }

        public async Task<Event> AddEvent(Event eventItem)
        {
            return await _eventRepository.AddEvent(eventItem);
        }

        public async Task<Event?> UpdateEvent(int eventId, Event eventItem)
        {
            return await _eventRepository.UpdateEvent(eventId, eventItem);
        }

        public async Task<bool> DeleteEvent(int eventId)
        {
            return await _eventRepository.DeleteEvent(eventId);
        }
    }
}
