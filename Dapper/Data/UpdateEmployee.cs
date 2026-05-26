using Dapper;
using Project2.Models;

namespace Project2.Data;

public class UpdateEmployee
{
    private readonly DbContext _context;

    public UpdateEmployee(DbContext context)
    {
        _context = context;
    }

    public async Task Update(Employee employee)
    {
        using var connection = _context.CreateConnection();

        string sql = @"
            UPDATE employee
            SET
                name = @Name,
                email = @Email,
                salary = @Salary
            WHERE id = @Id;
        ";

        await connection.ExecuteAsync(sql, employee);

        Console.WriteLine("Employee Updated Successfully");
    }
}