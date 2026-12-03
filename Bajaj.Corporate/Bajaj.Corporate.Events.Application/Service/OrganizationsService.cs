using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Service
{
    public class OrganizationsService
    {
        private readonly IOrganizationRepository _organizationRepository;

        public OrganizationsService(IOrganizationRepository organizationRepository)
        {
            _organizationRepository = organizationRepository;
        }

        public async Task<IEnumerable<Organization>> GetAllOrganizations()
        {
            return await _organizationRepository.GetAllOrganizations();
        }

        public async Task<Organization?> GetOrganizationDetails(int organizationId)
        {
            return await _organizationRepository.GetOrganizationDetails(organizationId);
        }

        public async Task<Organization> AddOrganization(Organization organization)
        {
            return await _organizationRepository.AddOrganization(organization);
        }

        public async Task<Organization?> UpdateOrganization(int organizationId, Organization organization)
        {
            return await _organizationRepository.UpdateOrganization(organizationId, organization);
        }

        public async Task<bool> DeleteOrganization(int organizationId)
        {
            return await _organizationRepository.DeleteOrganization(organizationId);
        }
    }
}
