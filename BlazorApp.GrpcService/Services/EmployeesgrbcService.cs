using BlazorApp.Infrasturcture.Models;
using BlazorApp.Repositories.Repositories;
using Grpc.Core;

namespace BlazorApp.GrpcService
{
    public class EmployeesgrbcService : EmployeesService.EmployeesServiceBase
    {
        private readonly IEmployeeRepository employeeRepository;

        public EmployeesgrbcService(IEmployeeRepository employeeRepository)
        {
            this.employeeRepository = employeeRepository;
        }

        public async override Task<getEmployeesResponse> getEmployees(getEmployeesRequest request, ServerCallContext context)
        {
            List<Employee> employees = await employeeRepository.GetEmployeesAsync();
            var result = employees.Select(e =>
            new employee
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                JobTitle = e.JobTitle,
                Salary = e.Salary,
            }).ToList();

            var response = new getEmployeesResponse();
            response.Employees.AddRange(result);
            return response;
        }
    }
}


