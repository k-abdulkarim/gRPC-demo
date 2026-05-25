using BlazorApp.Shared;

namespace BlazorApp.GrpcService.Client.Services
{
    public interface IEmployeesClientService
    {
        public Task<List<EmployeeViewModel>> GetEmployeesAsync();
    }
}
