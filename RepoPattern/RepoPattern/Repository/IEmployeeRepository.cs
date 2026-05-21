using RepoPattern.Model;

namespace RepoPattern.Repository
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee> GetEmployees(Guid companyId, bool trackChanges);
        Employee GetEmployee(Guid companyId, Guid employeeId, bool trackChanges);
            
            void UpdateEmployee(Employee employee);
            void DeleteEmployee(Employee employee);
        void CreateEmployeeForCompany(Guid companyId, Employee employee);
    }
}
