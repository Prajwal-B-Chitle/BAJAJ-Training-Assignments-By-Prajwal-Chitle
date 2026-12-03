using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contract
{
    public interface IEventRegistrationRepository
    {
        Task<IEnumerable<EventRegistration>> GetAllEventRegistrations();
        Task<EventRegistration?> GetEventRegistrationDetails(int eventRegistrationId);
        Task<EventRegistration> AddEventRegistration(EventRegistration eventRegistration);
        Task<EventRegistration?> UpdateEventRegistration(int eventRegistrationId, EventRegistration eventRegistration);
        Task<bool> DeleteEventRegistration(int eventRegistrationId);
    }
}
