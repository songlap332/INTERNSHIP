using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Week6.EmployeeDb.Dtos;

namespace Week6.EmployeeDb.Data;

public class EmployeeRepository(IConfiguration config)
{
    private SqlConnection Open() => new(config.GetConnectionString("Default"));

    // Stored procedures
    public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
    {
        await using var db = Open();
        return await db.QueryAsync<EmployeeDto>("dbo.usp_Employee_GetAll",
            commandType: CommandType.StoredProcedure);
    }

    public async Task<EmployeeDto?> GetAsync(int id)
    {
        await using var db = Open();
        return await db.QuerySingleOrDefaultAsync<EmployeeDto>("dbo.usp_Employee_GetById",
            new { Id = id }, commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CreateAsync(EmployeeSaveDto dto)
    {
        await using var db = Open();
        return await db.ExecuteScalarAsync<int>("dbo.usp_Employee_Create",
            new { dto.Name, dto.Salary, dto.DepartmentId },
            commandType: CommandType.StoredProcedure);
    }

    // Transaction + parameterized queries: update and salary history succeed or fail together
    public async Task<bool> UpdateAsync(int id, EmployeeSaveDto dto)
    {
        await using var db = Open();
        await db.OpenAsync();
        await using var tx = (SqlTransaction)await db.BeginTransactionAsync();

        // UPDLOCK stops another request changing the salary in between
        decimal? oldSalary = await db.QuerySingleOrDefaultAsync<decimal?>(
            "SELECT Salary FROM dbo.Employee WITH (UPDLOCK) WHERE EmployeeId = @id",
            new { id }, tx);
        if (oldSalary is null) return false;   // disposing tx rolls back

        await db.ExecuteAsync(
            "UPDATE dbo.Employee SET Name = @Name, Salary = @Salary, DepartmentId = @DepartmentId WHERE EmployeeId = @id",
            new { id, dto.Name, dto.Salary, dto.DepartmentId }, tx);

        if (oldSalary != dto.Salary)
            await db.ExecuteAsync(
                "INSERT INTO dbo.SalaryHistory (EmployeeId, OldSalary, NewSalary) VALUES (@id, @oldSalary, @Salary)",
                new { id, oldSalary, dto.Salary }, tx);

        await tx.CommitAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var db = Open();
        return await db.ExecuteAsync("DELETE FROM dbo.Employee WHERE EmployeeId = @id", new { id }) > 0;
    }
}
