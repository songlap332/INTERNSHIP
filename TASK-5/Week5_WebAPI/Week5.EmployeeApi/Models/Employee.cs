using System.ComponentModel.DataAnnotations;

namespace Week5.EmployeeApi.Models;

public record Employee(int Id, string Name, string Department, decimal Salary);

public class EmployeeRequest
{
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, StringLength(50)]  public string Department { get; set; } = "";
    [Range(0, 10_000_000)]        public decimal Salary { get; set; }
}
