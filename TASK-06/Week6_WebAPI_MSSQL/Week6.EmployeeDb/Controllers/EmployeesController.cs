using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Week6.EmployeeDb.Data;
using Week6.EmployeeDb.Dtos;

namespace Week6.EmployeeDb.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController(EmployeeRepository repo) : ControllerBase
{
    private const int ForeignKeyError = 547;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAll() =>
        Ok(await repo.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeDto>> Get(int id) =>
        await repo.GetAsync(id) is { } e ? Ok(e) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeSaveDto dto)
    {
        try
        {
            int id = await repo.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id }, await repo.GetAsync(id));
        }
        catch (SqlException ex) when (ex.Number == ForeignKeyError)
        {
            return BadRequest("Department does not exist.");
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EmployeeSaveDto dto)
    {
        try
        {
            return await repo.UpdateAsync(id, dto) ? NoContent() : NotFound();
        }
        catch (SqlException ex) when (ex.Number == ForeignKeyError)
        {
            return BadRequest("Department does not exist.");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await repo.DeleteAsync(id) ? NoContent() : NotFound();
}
