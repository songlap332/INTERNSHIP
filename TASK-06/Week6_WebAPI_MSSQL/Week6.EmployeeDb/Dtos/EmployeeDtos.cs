using System.ComponentModel.DataAnnotations;

namespace Week6.EmployeeDb.Dtos;

// DTOs: the shapes sent to and received from the client
public class EmployeeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Salary { get; set; }
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "";
}

public class EmployeeSaveDto
{
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Range(0, 10_000_000)]        public decimal Salary { get; set; }
    [Range(1, int.MaxValue)]      public int DepartmentId { get; set; }
}
