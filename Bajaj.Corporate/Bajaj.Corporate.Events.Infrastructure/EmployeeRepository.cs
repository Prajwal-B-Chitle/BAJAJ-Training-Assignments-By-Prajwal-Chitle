using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DbContext _context;

        public EmployeeRepository(DbContext context) => _context = context;

        public async Task<IEnumerable<Employee>> GetAllEmployees() => await _context.Employees
            .Include(e => e.Organization)
            .Include(e => e.Department)
            .ToListAsync();

        public async Task<Employee?> GetEmployeeDetails(int employeeId) => await _context.Employees
            .Include(e => e.Organization)
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == employeeId);

        public async Task<Employee> AddEmployee(Employee employee)
        {
            await ValidateEmployee(employee);
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<Employee?> UpdateEmployee(int employeeId, Employee employee)
        {
            var existing = await _context.Employees.FirstOrDefaultAsync(e => e.Id == employeeId);
            if (existing == null) return null;
            await ValidateEmployee(employee, employeeId);
            existing.UserId = employee.UserId;
            existing.OrganizationId = employee.OrganizationId;
            existing.DepartmentId = employee.DepartmentId;
            existing.EmployeeCode = employee.EmployeeCode;
            existing.FullName = employee.FullName;
            existing.Email = employee.Email;
            existing.Role = employee.Role;
            existing.IsActive = employee.IsActive;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteEmployee(int employeeId)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == employeeId);
            if (employee == null) return false;
            if (await _context.Events.AnyAsync(e => e.OrganizerId == employeeId) ||
                await _context.EventRegistrations.AnyAsync(r => r.EmployeeId == employeeId) ||
                await _context.EventFeedbacks.AnyAsync(f => f.EmployeeId == employeeId))
                throw new InvalidOperationException("Employee cannot be deleted while they organize events or have registrations or feedback.");
            if (await _context.Users.AnyAsync(u => u.UserId == employee.UserId))
                throw new InvalidOperationException("Employee cannot be deleted while the linked user exists.");
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task ValidateEmployee(Employee employee, int? employeeId = null)
        {
            if (!await _context.Users.AnyAsync(u => u.UserId == employee.UserId))
                throw new ArgumentException("The linked user does not exist.");
            if (!await _context.Organizations.AnyAsync(o => o.Id == employee.OrganizationId))
                throw new ArgumentException("Organization does not exist.");
            if (!await _context.Departments.AnyAsync(d => d.Id == employee.DepartmentId && d.OrganizationId == employee.OrganizationId))
                throw new ArgumentException("Department does not exist in the specified organization.");
            if (await _context.Employees.AnyAsync(e => e.Id != employeeId && e.UserId == employee.UserId))
                throw new ArgumentException("The user is already linked to an employee.");
            if (await _context.Employees.AnyAsync(e => e.Id != employeeId && e.EmployeeCode == employee.EmployeeCode))
                throw new ArgumentException("An employee with this employee code already exists.");
            if (await _context.Employees.AnyAsync(e => e.Id != employeeId && e.Email == employee.Email))
                throw new ArgumentException("An employee with this email already exists.");
        }
    }
}
