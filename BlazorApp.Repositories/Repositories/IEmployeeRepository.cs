using BlazorApp.Infrasturcture.Models;

namespace BlazorApp.Repositories.Repositories
{
    public interface IEmployeeRepository
    {
        public Task<List<Employee>> GetEmployeesAsync();
    }
}
