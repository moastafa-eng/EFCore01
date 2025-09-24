using EFCore01.Contexts;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EFCore01
{
    internal class Program
    {
        static void Main()
        {
            APPDbContext context = new APPDbContext();

            /*context.Database.Migrate();*/ // To Create Database and Tables

            //var Result = context.Employee.Select(e => new { EmpName = e.Name, EmpSalary = e.Salary, EmpEmial = e.Email });

            //foreach(var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
        }
    }
}
