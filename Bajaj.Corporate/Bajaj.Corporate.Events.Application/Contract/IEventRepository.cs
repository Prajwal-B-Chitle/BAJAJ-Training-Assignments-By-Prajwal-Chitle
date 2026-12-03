using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contract
{
    public interface IEventRepository
    {
        Task<IEnumerable<Event>> GetAllEvents();
        Task<Event?> GetEventDetails(int eventId);
        Task<Event> AddEvent(Event eventItem);
        Task<Event?> UpdateEvent(int eventId, Event eventItem);
        Task<bool> DeleteEvent(int eventId);
    }
}
