using Dapper;
using Project2.Models;

namespace Project2.Data;

public class InsertEmployee
{
    private readonly DbContext _context;

    public InsertEmployee(DbContext context)
    {
        _context = context;
    }

    public async Task AddEmployee(Employee employee)
    {
        using var connection = _context.CreateConnection();

        string sql = @"
            INSERT INTO employee(name, email, salary)
            VALUES(@Name, @Email, @Salary);
        ";

        await connection.ExecuteAsync(sql, employee);

        Console.WriteLine("Employee Inserted Successfully");
    }
}