using RepoPattern.Model;
using RepoPattern.Repository;

namespace RepoPattern.Interfaces
{
    public class EmployeeRepository: RepositoryBase<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }
        public IEnumerable<Employee> GetAllEmployees(bool trackChanges) =>
            FindAll(trackChanges).OrderBy(e => e.Name).ToList();
        public IEnumerable<Employee> GetByIds(IEnumerable<Guid> ids, bool trackChanges) =>
            FindByCondition(e => ids.Contains(e.Id), trackChanges).ToList();
        public void CreateEmployee(Employee employee) => Create(employee);
        public void UpdateEmployee(Employee employee) => Update(employee);
        public void DeleteEmployee(Employee employee) => Delete(employee);

        public IEnumerable<Employee> GetEmployees(Guid companyId, bool trackChanges) =>
             FindByCondition(e => e.CompanyId.Equals(companyId), trackChanges).OrderBy(e => e.Name).ToList();
      
        public Employee GetEmployee(Guid companyId, Guid employeeId, bool trackChanges)=>
             FindByCondition(e => e.CompanyId.Equals(companyId) && e.Id.Equals(employeeId), trackChanges).SingleOrDefault();


        public void CreateEmployee(Guid companyId, Employee employee)
        {
            throw new NotImplementedException();
        }

        public void CreateEmployeeForCompany(Guid companyId, Employee employee)
        {
            employee.CompanyId = companyId;
            Create(employee);
        }
    }
}
