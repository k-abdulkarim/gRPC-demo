using BlazorApp.Infrasturcture.Models;

namespace BlazorApp.Services.Repositories
{
    public interface IEmployeeRepository
    {
        public Task<List<Employee>> GetEmployeesAsync();
    }
}
