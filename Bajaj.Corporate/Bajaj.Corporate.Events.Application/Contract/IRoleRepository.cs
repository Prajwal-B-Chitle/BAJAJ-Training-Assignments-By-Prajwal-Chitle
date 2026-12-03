using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contract
{
    public interface IRoleRepository
    {
        // Get All Roles
        Task<IEnumerable<Role>> GetAllRoles();

        // Get Role Details
        Task<Role?> GetRoleDetails(int roleId);

        // Add New Role
        Task<Role> AddRole(Role role);

        // Update Role
        Task<Role?> UpdateRole(int roleId, Role role);

        // Delete Role
        Task<bool> DeleteRole(int roleId);
    }
}