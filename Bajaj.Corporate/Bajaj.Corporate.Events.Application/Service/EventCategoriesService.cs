using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Service
{
    public class EventCategoriesService
    {
        private readonly IEventCategoryRepository _eventCategoryRepository;

        public EventCategoriesService(IEventCategoryRepository eventCategoryRepository)
        {
            _eventCategoryRepository = eventCategoryRepository;
        }

        public async Task<IEnumerable<EventCategory>> GetAllEventCategories()
        {
            return await _eventCategoryRepository.GetAllEventCategories();
        }

        public async Task<EventCategory?> GetEventCategoryDetails(int eventCategoryId)
        {
            return await _eventCategoryRepository.GetEventCategoryDetails(eventCategoryId);
        }

        public async Task<EventCategory> AddEventCategory(EventCategory eventCategory)
        {
            return await _eventCategoryRepository.AddEventCategory(eventCategory);
        }

        public async Task<EventCategory?> UpdateEventCategory(int eventCategoryId, EventCategory eventCategory)
        {
            return await _eventCategoryRepository.UpdateEventCategory(eventCategoryId, eventCategory);
        }

        public async Task<bool> DeleteEventCategory(int eventCategoryId)
        {
            return await _eventCategoryRepository.DeleteEventCategory(eventCategoryId);
        }
    }
}
