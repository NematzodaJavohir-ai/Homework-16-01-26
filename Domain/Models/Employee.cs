using System;

namespace Domain.Models;

public class Employee
{
   public string Firstname{get;set;}=string.Empty;
   public string LastName{ get;set;}=string.Empty;
   public DateTime Birthday{get; set;}

   public decimal Salary{get;set;}
   public Department Department{get;set;}

}
