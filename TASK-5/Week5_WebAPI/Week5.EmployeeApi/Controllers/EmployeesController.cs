using Microsoft.AspNetCore.Mvc;
using Week5.EmployeeApi.Models;

namespace Week5.EmployeeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController(EmployeeStore store) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Employee>> GetAll() => Ok(store.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<Employee> Get(int id) =>
        store.Get(id) is { } e ? Ok(e) : NotFound();

    [HttpPost]
    public ActionResult<Employee> Create(EmployeeRequest request)
    {
        var created = store.Add(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, EmployeeRequest request) =>
        store.Update(id, request) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) =>
        store.Delete(id) ? NoContent() : NotFound();
}
