using BlazorApp.Infrasturcture.Data;
using BlazorApp.Infrasturcture.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp.Repositories.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext dbContext;

        public EmployeeRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<Employee>> GetEmployeesAsync()
        {
            var employees = await dbContext.Employees.ToListAsync();
            return employees;
        }
    }
}
