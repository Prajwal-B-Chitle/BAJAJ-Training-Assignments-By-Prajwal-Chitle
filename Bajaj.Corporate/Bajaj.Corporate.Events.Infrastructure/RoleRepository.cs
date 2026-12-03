using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure
{
    public class RoleRepository : IRoleRepository
    {
        private readonly DbContext _context;

        public RoleRepository(DbContext context)
        {
            _context = context;
        }

        // Get All Roles
        public async Task<IEnumerable<Role>> GetAllRoles()
        {
            return await _context.Roles
                .ToListAsync();
        }

        // Get Role Details
        public async Task<Role?> GetRoleDetails(int roleId)
        {
            return await _context.Roles
                .Include(r => r.Users)
                .FirstOrDefaultAsync(r => r.RoleId == roleId);
        }

        // Add New Role
        public async Task<Role> AddRole(Role role)
        {
            _context.Roles.Add(role);

            await _context.SaveChangesAsync();

            return role;
        }

        // Update Role
        public async Task<Role?> UpdateRole(int roleId, Role role)
        {
            var existingRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleId == roleId);

            if (existingRole == null)
                return null;

            existingRole.RoleName = role.RoleName;
            existingRole.Description = role.Description;

            await _context.SaveChangesAsync();

            return existingRole;
        }

        // Delete Role
        public async Task<bool> DeleteRole(int roleId)
        {
            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleId == roleId);

            if (role == null)
                return false;

            _context.Roles.Remove(role);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}