using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contract
{
    public interface IEventCategoryRepository
    {
        Task<IEnumerable<EventCategory>> GetAllEventCategories();
        Task<EventCategory?> GetEventCategoryDetails(int eventCategoryId);
        Task<EventCategory> AddEventCategory(EventCategory eventCategory);
        Task<EventCategory?> UpdateEventCategory(int eventCategoryId, EventCategory eventCategory);
        Task<bool> DeleteEventCategory(int eventCategoryId);
    }
}
