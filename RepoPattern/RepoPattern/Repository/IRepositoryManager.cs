using RepoPattern.Model;

namespace RepoPattern.Repository
{
    public interface IRepositoryManager
    {
        ICompanyRepository Company { get; }
        IEmployeeRepository Employee { get; }
         void Save();
    }
    
}
