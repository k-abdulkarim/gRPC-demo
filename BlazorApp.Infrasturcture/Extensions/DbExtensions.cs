using BlazorApp.Infrasturcture.Data;
using BlazorApp.Infrasturcture.Models;
using Bogus;

namespace BlazorApp.Infrasturcture.Extensions
{
    public static class DbExtensions
    {
        public static async Task SeedDatabaseAsync(this AppDbContext context)
        {
            if (context.Employees.Any()) return;
            context.Employees.AddRange(GetEmployees());
            await context.SaveChangesAsync();
        }

        public static List<Employee> GetEmployees(int count = 200)
        {
            var employeeFaker = new Faker<Employee>()
                .RuleFor(e => e.FirstName, f => f.Name.FirstName())
                .RuleFor(e => e.LastName, f => f.Name.LastName())
                .RuleFor(e => e.Email, (f, e) => f.Internet.Email(e.FirstName))
                .RuleFor(e => e.JobTitle, f => f.Name.JobTitle())
                .RuleFor(e => e.Salary, f => f.Random.Number(5000, 10000));

            return employeeFaker.Generate(count);
        }
    }
}
