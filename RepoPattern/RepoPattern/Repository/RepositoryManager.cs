using RepoPattern.Interfaces;
using RepoPattern.Model;

namespace RepoPattern.Repository
{
    public class RepositoryManager : IRepositoryManager
    {
        RepositoryContext _repositoryContext;
        ICompanyRepository _companyRepository;
        IEmployeeRepository _employeeRepository;
        public RepositoryManager(RepositoryContext repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }
        public ICompanyRepository Company
        {
            get
            {
                if (_companyRepository == null)
                    _companyRepository = new CompanyRepository(_repositoryContext);
                return _companyRepository;
            }
        }
        public IEmployeeRepository Employee
        {
            get
            {
                if (_employeeRepository == null)
                    _employeeRepository = new EmployeeRepository(_repositoryContext);
                return _employeeRepository;
            }
        }
        public void Save()
        {
            _repositoryContext.SaveChanges();
        }
    }
}
