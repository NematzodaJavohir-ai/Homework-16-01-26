using System;
using Domain.Models;

namespace Infrastructure.Services;

public class EmployeeServices
{
   List<Employee> _employees = new List<Employee>{};
   public List<Employee> GetEmployees()
   {
      return _employees;
   }
   public void AddEmployee(Employee employee)
   {
      _employees.Add(employee);
   }
   public int CountEmployee()
   {
      return _employees.Count();
   }
}
