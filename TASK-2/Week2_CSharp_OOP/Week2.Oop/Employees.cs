namespace Week2.Oop;

public interface IPayable
{
    decimal CalculateSalary();
}
public abstract class Employee : IPayable
{
    private string _name = "";

    public int Id { get; }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be empty.");
            _name = value.Trim();
        }
    }

    protected Employee(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public abstract string Type { get; }
    public abstract decimal CalculateSalary();

    public virtual string Describe() =>
        $"#{Id} {Name,-10} {Type,-10} Salary: {CalculateSalary():N2} BDT";
}

public class FullTimeEmployee(int id, string name, decimal monthlySalary) : Employee(id, name)
{
    public override string Type => "Full-time";
    public override decimal CalculateSalary() => monthlySalary;
}

public class PartTimeEmployee(int id, string name, int hours, decimal hourlyRate) : Employee(id, name)
{
    public override string Type => "Part-time";
    public override decimal CalculateSalary() => hours * hourlyRate;
}

public class Manager(int id, string name, decimal monthlySalary, decimal bonus)
    : FullTimeEmployee(id, name, monthlySalary)
{
    public override string Type => "Manager";
    public override decimal CalculateSalary() => base.CalculateSalary() + bonus;
    public override string Describe() => base.Describe() + $" (bonus {bonus:N2})";
}
