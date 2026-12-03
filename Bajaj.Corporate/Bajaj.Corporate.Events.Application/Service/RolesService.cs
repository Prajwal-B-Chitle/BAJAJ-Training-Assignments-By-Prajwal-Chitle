using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Service
{
    public class RolesService
    {
        private readonly IRoleRepository _roleRepository;

        public RolesService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        // Get All Roles
        public async Task<IEnumerable<Role>> GetAllRoles()
        {
            return await _roleRepository.GetAllRoles();
        }

        // Get Role Details
        public async Task<Role?> GetRoleDetails(int roleId)
        {
            return await _roleRepository.GetRoleDetails(roleId);
        }

        // Add New Role
        public async Task<Role> AddRole(Role role)
        {
            return await _roleRepository.AddRole(role);
        }

        // Update Role
        public async Task<Role?> UpdateRole(int roleId, Role role)
        {
            return await _roleRepository.UpdateRole(roleId, role);
        }

        // Delete Role
        public async Task<bool> DeleteRole(int roleId)
        {
            return await _roleRepository.DeleteRole(roleId);
        }
    }
}