using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Service
{
    public class EventRegistrationsService
    {
        private readonly IEventRegistrationRepository _eventRegistrationRepository;

        public EventRegistrationsService(IEventRegistrationRepository eventRegistrationRepository)
        {
            _eventRegistrationRepository = eventRegistrationRepository;
        }

        public async Task<IEnumerable<EventRegistration>> GetAllEventRegistrations()
        {
            return await _eventRegistrationRepository.GetAllEventRegistrations();
        }

        public async Task<EventRegistration?> GetEventRegistrationDetails(int eventRegistrationId)
        {
            return await _eventRegistrationRepository.GetEventRegistrationDetails(eventRegistrationId);
        }

        public async Task<EventRegistration> AddEventRegistration(EventRegistration eventRegistration)
        {
            return await _eventRegistrationRepository.AddEventRegistration(eventRegistration);
        }

        public async Task<EventRegistration?> UpdateEventRegistration(int eventRegistrationId, EventRegistration eventRegistration)
        {
            return await _eventRegistrationRepository.UpdateEventRegistration(eventRegistrationId, eventRegistration);
        }

        public async Task<bool> DeleteEventRegistration(int eventRegistrationId)
        {
            return await _eventRegistrationRepository.DeleteEventRegistration(eventRegistrationId);
        }
    }
}
