using System.ComponentModel.DataAnnotations;

namespace BlazorApp.Infrasturcture.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Email { get; set; }
        public string JobTitle { get; set; }
        public int Salary { get; set; }
    }
}
