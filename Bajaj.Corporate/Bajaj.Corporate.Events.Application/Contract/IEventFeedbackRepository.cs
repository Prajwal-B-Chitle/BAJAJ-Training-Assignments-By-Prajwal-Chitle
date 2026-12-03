using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contract
{
    public interface IEventFeedbackRepository
    {
        Task<IEnumerable<EventFeedback>> GetAllEventFeedbacks();
        Task<EventFeedback?> GetEventFeedbackDetails(int eventFeedbackId);
        Task<EventFeedback> AddEventFeedback(EventFeedback eventFeedback);
        Task<EventFeedback?> UpdateEventFeedback(int eventFeedbackId, EventFeedback eventFeedback);
        Task<bool> DeleteEventFeedback(int eventFeedbackId);
    }
}
