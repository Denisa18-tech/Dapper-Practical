using Project2.Data;
using Project2.Models;

var connectionString =
    "Host=localhost;Port=5432;Database=MyDapperDB;Username=postgres;Password=Welcome@123";

var dbContext = new DbContext(connectionString);


// INSERT
var insertEmployee = new InsertEmployee(dbContext);

await insertEmployee.AddEmployee(new Employee
{
    Name = "Vidhi",
    Email = "Vidhi@gmail.com",
    Salary = 45000
});

// GET ALL
var getEmployees = new GetEmployees(dbContext);

var employees = await getEmployees.GetAll();

Console.WriteLine("\nEmployee List:");

foreach (var emp in employees)
{
    Console.WriteLine(
        $"Id: {emp.Id}, Name: {emp.Name}, Email: {emp.Email}, Salary: {emp.Salary}");
}


// UPDATE
var updateEmployee = new UpdateEmployee(dbContext);

await updateEmployee.Update(new Employee
{
    Id = 1,
    Name = "Rahul Updated",
    Email = "rahulupdated@gmail.com",
    Salary = 70000
});


// DELETE
var deleteEmployee = new DeleteEmployee(dbContext);

await deleteEmployee.Delete(6);