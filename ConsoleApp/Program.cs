using Domain.Models;
using Infrastructure.Services;
var employee1=new Employee
{
    Firstname="John",
    LastName="David",
    Birthday=new DateTime(2000, 2, 1),
    Salary=123.00m,
    


};
var employee2=new Employee
{
    Firstname="Franck",
    LastName="Ribery",
    Birthday=new DateTime(2005,12,02),
    Salary=343.00m,
    


};
EmployeeServices employeeServices=new EmployeeServices();
employeeServices.AddEmployee(employee1);
employeeServices.AddEmployee(employee2);
List<Employee> employees=employeeServices.GetEmployees();
foreach(var a1 in employees)
{
    Console.WriteLine($"Name:{a1.Firstname}");
    Console.WriteLine($"Lastname:{a1.LastName}");
    Console.WriteLine($"Birthday:{a1.Birthday}");
    Console.WriteLine($"Salary:{a1.Salary}$");
    Console.WriteLine();
}
Console.WriteLine($"Rabochie: {employeeServices.CountEmployee()}");
var department1=new Department
{
    Name="Salim",
    Description="Salim is a Student",

};
var department2=new Department
{
    Name="Muhammad",
    Description="Muhammad is a Student",
    
};
DepartmentServices departmentServices =new DepartmentServices();
departmentServices.AddDepartaments(department1);
departmentServices.AddDepartaments(department2);
List<Department> departments=departmentServices.GetDepartments();
foreach(var departs in departments)
{
    Console.WriteLine($"Name: {departs.Name}");
    Console.WriteLine($"Discraption: {departs.Description}");
}
Console.WriteLine($"Rabochie: {departmentServices.CountDepartmnet()}");
