using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure
{
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly DbContext _context;

        public OrganizationRepository(DbContext context) => _context = context;

        public async Task<IEnumerable<Organization>> GetAllOrganizations() => await _context.Organizations.ToListAsync();

        public async Task<Organization?> GetOrganizationDetails(int organizationId) => await _context.Organizations
            .Include(o => o.Departments)
            .Include(o => o.Employees)
            .Include(o => o.EventCategories)
            .Include(o => o.Venues)
            .Include(o => o.Events)
            .FirstOrDefaultAsync(o => o.Id == organizationId);

        public async Task<Organization> AddOrganization(Organization organization)
        {
            await ValidateDomain(organization.Domain);
            _context.Organizations.Add(organization);
            await _context.SaveChangesAsync();
            return organization;
        }

        public async Task<Organization?> UpdateOrganization(int organizationId, Organization organization)
        {
            var existing = await _context.Organizations.FirstOrDefaultAsync(o => o.Id == organizationId);
            if (existing == null) return null;
            await ValidateDomain(organization.Domain, organizationId);
            existing.Name = organization.Name;
            existing.Domain = organization.Domain;
            existing.LogoUrl = organization.LogoUrl;
            existing.CreatedAt = organization.CreatedAt;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteOrganization(int organizationId)
        {
            var organization = await _context.Organizations.FirstOrDefaultAsync(o => o.Id == organizationId);
            if (organization == null) return false;
            if (await _context.Departments.AnyAsync(d => d.OrganizationId == organizationId) ||
                await _context.Employees.AnyAsync(e => e.OrganizationId == organizationId) ||
                await _context.EventCategories.AnyAsync(c => c.OrganizationId == organizationId) ||
                await _context.Venues.AnyAsync(v => v.OrganizationId == organizationId) ||
                await _context.Events.AnyAsync(e => e.OrganizationId == organizationId))
                throw new InvalidOperationException("Organization cannot be deleted while it has departments, employees, categories, venues, or events.");
            _context.Organizations.Remove(organization);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task ValidateDomain(string? domain, int? organizationId = null)
        {
            if (domain != null && await _context.Organizations.AnyAsync(o => o.Domain == domain && o.Id != organizationId))
                throw new ArgumentException("An organization with this domain already exists.");
        }
    }
}
