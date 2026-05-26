using Dapper;
using Project2.Models;
using System.Data;

namespace Project2.Data;

public class AddEmployeeSP
{
    private readonly DbContext _context;

    public AddEmployeeSP(DbContext context)
    {
        _context = context;
    }

    public async Task Add(Employee employee)
    {
        using var connection = _context.CreateConnection();

        var parameters = new
        {
            p_name = employee.Name,
            p_email = employee.Email,
            p_salary = employee.Salary
        };

        await connection.ExecuteAsync(
            "CALL sp_add_employee(@p_name, @p_email, @p_salary)",
            parameters
        );

        Console.WriteLine("Employee Added Using Stored Procedure");
    }
}