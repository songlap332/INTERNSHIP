using System.Collections.Concurrent;

namespace Week5.EmployeeApi.Models;

public class EmployeeStore
{
    private readonly ConcurrentDictionary<int, Employee> _data = new();
    private int _lastId;

    public EmployeeStore()
    {
        Add(new() { Name = "Rahim", Department = "IT", Salary = 55000 });
        Add(new() { Name = "Karim", Department = "HR", Salary = 42000 });
    }

    public IEnumerable<Employee> GetAll() => _data.Values.OrderBy(e => e.Id);

    public Employee? Get(int id) => _data.GetValueOrDefault(id);

    public Employee Add(EmployeeRequest r)
    {
        int id = Interlocked.Increment(ref _lastId);
        return _data[id] = new(id, r.Name, r.Department, r.Salary);
    }

    public bool Update(int id, EmployeeRequest r) =>
        _data.TryGetValue(id, out var old) &&
        _data.TryUpdate(id, new(id, r.Name, r.Department, r.Salary), old);

    public bool Delete(int id) => _data.TryRemove(id, out _);
}
