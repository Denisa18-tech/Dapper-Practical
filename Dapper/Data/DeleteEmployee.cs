using Dapper;

namespace Project2.Data;

public class DeleteEmployee
{
    private readonly DbContext _context;

    public DeleteEmployee(DbContext context)
    {
        _context = context;
    }

    public async Task Delete(int id)
    {
        using var connection = _context.CreateConnection();

        string sql = "DELETE FROM employee WHERE id = @Id";

        await connection.ExecuteAsync(sql, new { Id = id });

        Console.WriteLine("Employee Deleted Successfully");
    }
}