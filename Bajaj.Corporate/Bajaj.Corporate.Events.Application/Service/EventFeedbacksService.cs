using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Service
{
    public class EventFeedbacksService
    {
        private readonly IEventFeedbackRepository _eventFeedbackRepository;

        public EventFeedbacksService(IEventFeedbackRepository eventFeedbackRepository)
        {
            _eventFeedbackRepository = eventFeedbackRepository;
        }

        public async Task<IEnumerable<EventFeedback>> GetAllEventFeedbacks()
        {
            return await _eventFeedbackRepository.GetAllEventFeedbacks();
        }

        public async Task<EventFeedback?> GetEventFeedbackDetails(int eventFeedbackId)
        {
            return await _eventFeedbackRepository.GetEventFeedbackDetails(eventFeedbackId);
        }

        public async Task<EventFeedback> AddEventFeedback(EventFeedback eventFeedback)
        {
            return await _eventFeedbackRepository.AddEventFeedback(eventFeedback);
        }

        public async Task<EventFeedback?> UpdateEventFeedback(int eventFeedbackId, EventFeedback eventFeedback)
        {
            return await _eventFeedbackRepository.UpdateEventFeedback(eventFeedbackId, eventFeedback);
        }

        public async Task<bool> DeleteEventFeedback(int eventFeedbackId)
        {
            return await _eventFeedbackRepository.DeleteEventFeedback(eventFeedbackId);
        }
    }
}
