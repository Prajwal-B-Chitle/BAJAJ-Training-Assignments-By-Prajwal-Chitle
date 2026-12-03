using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure
{
    public class EventCategoryRepository : IEventCategoryRepository
    {
        private readonly DbContext _context;

        public EventCategoryRepository(DbContext context) => _context = context;

        public async Task<IEnumerable<EventCategory>> GetAllEventCategories() => await _context.EventCategories.ToListAsync();

        public async Task<EventCategory?> GetEventCategoryDetails(int eventCategoryId) => await _context.EventCategories
            .Include(c => c.Organization)
            .Include(c => c.Events)
            .FirstOrDefaultAsync(c => c.Id == eventCategoryId);

        public async Task<EventCategory> AddEventCategory(EventCategory eventCategory)
        {
            await ValidateOrganization(eventCategory.OrganizationId);
            _context.EventCategories.Add(eventCategory);
            await _context.SaveChangesAsync();
            return eventCategory;
        }

        public async Task<EventCategory?> UpdateEventCategory(int eventCategoryId, EventCategory eventCategory)
        {
            var existing = await _context.EventCategories.FirstOrDefaultAsync(c => c.Id == eventCategoryId);
            if (existing == null) return null;
            await ValidateOrganization(eventCategory.OrganizationId);
            existing.OrganizationId = eventCategory.OrganizationId;
            existing.Name = eventCategory.Name;
            existing.Description = eventCategory.Description;
            existing.ColorCode = eventCategory.ColorCode;
            existing.Icon = eventCategory.Icon;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteEventCategory(int eventCategoryId)
        {
            var category = await _context.EventCategories.FirstOrDefaultAsync(c => c.Id == eventCategoryId);
            if (category == null) return false;
            if (await _context.Events.AnyAsync(e => e.CategoryId == eventCategoryId))
                throw new InvalidOperationException("Event category cannot be deleted while events use it.");
            _context.EventCategories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task ValidateOrganization(int organizationId)
        {
            if (!await _context.Organizations.AnyAsync(o => o.Id == organizationId))
                throw new ArgumentException("Organization does not exist.");
        }
    }
}
