using Dapper;
using Project2.Models;

namespace Project2.Data;

public class GetEmployees
{
    private readonly DbContext _context;

    public GetEmployees(DbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Employee>> GetAll()
    {
        using var connection = _context.CreateConnection();

        string sql = "SELECT * FROM employee";

        var employees = await connection.QueryAsync<Employee>(sql);

        return employees;
    }
}