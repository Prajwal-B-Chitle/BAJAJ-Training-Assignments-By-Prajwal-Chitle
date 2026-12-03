using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contract
{
    public interface IOrganizationRepository
    {
        Task<IEnumerable<Organization>> GetAllOrganizations();
        Task<Organization?> GetOrganizationDetails(int organizationId);
        Task<Organization> AddOrganization(Organization organization);
        Task<Organization?> UpdateOrganization(int organizationId, Organization organization);
        Task<bool> DeleteOrganization(int organizationId);
    }
}
