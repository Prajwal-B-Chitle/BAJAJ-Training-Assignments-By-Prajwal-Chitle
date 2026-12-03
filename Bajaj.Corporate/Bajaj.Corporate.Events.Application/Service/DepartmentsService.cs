using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Service
{
    public class DepartmentsService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentsService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<IEnumerable<Department>> GetAllDepartments()
        {
            return await _departmentRepository.GetAllDepartments();
        }

        public async Task<Department?> GetDepartmentDetails(int departmentId)
        {
            return await _departmentRepository.GetDepartmentDetails(departmentId);
        }

        public async Task<Department> AddDepartment(Department department)
        {
            return await _departmentRepository.AddDepartment(department);
        }

        public async Task<Department?> UpdateDepartment(int departmentId, Department department)
        {
            return await _departmentRepository.UpdateDepartment(departmentId, department);
        }

        public async Task<bool> DeleteDepartment(int departmentId)
        {
            return await _departmentRepository.DeleteDepartment(departmentId);
        }
    }
}
