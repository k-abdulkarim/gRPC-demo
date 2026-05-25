using BlazorApp.Shared;
using Grpc.Net.Client;

namespace BlazorApp.GrpcService.Client.Services
{
    public class EmployeesClientService : IEmployeesClientService
    {
        private readonly GrpcChannel grpcChannel;

        public EmployeesClientService(GrpcChannel grpcChannel)
        {
            this.grpcChannel = grpcChannel;
        }
        public async Task<List<EmployeeViewModel>> GetEmployeesAsync()
        {
            var client = new EmployeesService.EmployeesServiceClient(grpcChannel);
            var request = new getEmployeesRequest();
            getEmployeesResponse? response = client.getEmployees(request);
            return response.Employees.Select(e =>
            new EmployeeViewModel
            {
                Id = e.Id,
                FullName = e.FirstName + ' ' + e.LastName,
                Email = e.Email,
                JobTitle = e.JobTitle,
                Salary = e.Salary,
            }).ToList();

        }

    }
}
