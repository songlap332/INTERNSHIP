using Week2.Oop;

List<Employee> employees =
[
    new FullTimeEmployee(1, "Rahim", 45000),
    new PartTimeEmployee(2, "Karim", 80, 300),
    new Manager(3, "Nusrat", 70000, 15000)
];

Console.WriteLine("=== Employee Management ===");

foreach (Employee e in employees)
    Console.WriteLine(e.Describe());

Console.WriteLine($"\nTotal monthly payroll: {employees.Sum(e => e.CalculateSalary()):N2} BDT");

try
{
    employees[0].Name = "";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation: {ex.Message}");
}
