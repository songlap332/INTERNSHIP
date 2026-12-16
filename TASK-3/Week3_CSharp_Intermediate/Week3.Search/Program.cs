using Week3.Search;

var repo = new Repository<Employee>();
repo.Add(new(1, "Rahim", "IT", 55000));
repo.Add(new(2, "Karim", "HR", 42000));
repo.Add(new(3, "Nusrat", "IT", 72000));
repo.Add(new(4, "Sadia", "Accounts", 48000));
repo.Add(new(5, "Tanvir", "HR", 39000));

while (true)
{
    Console.WriteLine("\n1.All  2.Search name  3.Filter department  4.Min salary  5.Summary  6.Add  7.Delete  0.Exit");
    Console.Write("Choose: ");
    string? choice = Console.ReadLine()?.Trim();
    if (choice is null or "0") break;

    try
    {
        switch (choice)
        {
            case "1":
                Print(repo.GetAll().OrderBy(e => e.Id));
                break;
            case "2":
                string name = Ask("Name contains: ");
                Print(repo.GetAll().Where(e => e.Name.Contains(name, StringComparison.OrdinalIgnoreCase)));
                break;
            case "3":
                string dept = Ask("Department: ");
                Print(repo.GetAll().Where(e => e.Department.Equals(dept, StringComparison.OrdinalIgnoreCase)));
                break;
            case "4":
                decimal min = decimal.Parse(Ask("Minimum salary: "));
                Print(repo.GetAll().Where(e => e.Salary >= min).OrderByDescending(e => e.Salary));
                break;
            case "5":
                foreach (var g in repo.GetAll().GroupBy(e => e.Department))
                    Console.WriteLine($"{g.Key,-10} Count: {g.Count()}  Average: {g.Average(e => e.Salary):N2}");
                break;
            case "6":
                var employee = new Employee(
                    int.Parse(Ask("ID: ")),
                    Required("Name: "),
                    Required("Department: "),
                    decimal.Parse(Ask("Salary: ")));
                repo.Add(employee);
                Console.WriteLine("Added.");
                break;
            case "7":
                Console.WriteLine(repo.Remove(int.Parse(Ask("ID: "))) ? "Deleted." : "Not found.");
                break;
            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
    catch (Exception ex) when (ex is FormatException or OverflowException)
    {
        Console.WriteLine("Please enter a valid number.");
    }
    catch (Exception ex) when (ex is DuplicateIdException or ArgumentException)
    {
        Console.WriteLine(ex.Message);
    }
}

static string Ask(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine()?.Trim() ?? "";
}

static string Required(string prompt)
{
    string value = Ask(prompt);
    return value.Length > 0 ? value : throw new ArgumentException("This field is required.");
}

static void Print(IEnumerable<Employee> list)
{
    var rows = list.ToList();
    if (rows.Count == 0) { Console.WriteLine("No employees found."); return; }
    foreach (var e in rows)
        Console.WriteLine($"{e.Id,-4}{e.Name,-10}{e.Department,-10}{e.Salary,12:N2}");
}
