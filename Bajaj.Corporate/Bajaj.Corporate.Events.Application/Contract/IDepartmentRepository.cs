using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contract
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetAllDepartments();
        Task<Department?> GetDepartmentDetails(int departmentId);
        Task<Department> AddDepartment(Department department);
        Task<Department?> UpdateDepartment(int departmentId, Department department);
        Task<bool> DeleteDepartment(int departmentId);
    }
}
