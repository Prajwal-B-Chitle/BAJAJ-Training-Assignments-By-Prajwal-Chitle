using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly DbContext _context;

        public DepartmentRepository(DbContext context) => _context = context;

        public async Task<IEnumerable<Department>> GetAllDepartments() => await _context.Departments.ToListAsync();

        public async Task<Department?> GetDepartmentDetails(int departmentId) => await _context.Departments
            .Include(d => d.Organization)
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == departmentId);

        public async Task<Department> AddDepartment(Department department)
        {
            await ValidateOrganization(department.OrganizationId);
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
            return department;
        }

        public async Task<Department?> UpdateDepartment(int departmentId, Department department)
        {
            var existing = await _context.Departments.FirstOrDefaultAsync(d => d.Id == departmentId);
            if (existing == null) return null;
            await ValidateOrganization(department.OrganizationId);
            existing.OrganizationId = department.OrganizationId;
            existing.Name = department.Name;
            existing.Code = department.Code;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteDepartment(int departmentId)
        {
            var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == departmentId);
            if (department == null) return false;
            if (await _context.Employees.AnyAsync(e => e.DepartmentId == departmentId))
                throw new InvalidOperationException("Department cannot be deleted while employees are assigned to it.");
            _context.Departments.Remove(department);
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
