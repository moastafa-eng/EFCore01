using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore01.Entities
{
    // EF Core Support 4 ways for mapping classes in data base.
    // =============================
    // 1. By Convention[Default Behavior]
    // 2. Data Annotations [set of attributes used for data validation]
    // 3. Fluent APIs
    // 4. Class Configuration 

    // Class can be mapped using EF Core as [table, view, function]

    // Entity
    // POCO - Plain Old CLR Object
    //internal class Employee // Table
    //{
    //public int Id { get; set; } // public numeric Property named Id or EmployeeId --> Primary Key | Identity(1,1) : required
    //public string Name { get; set; } // Reference Type : required from type varchar(max)
    //public int Age { get; set; } // Value Type : required from type int
    //public double Salary { get; set; } // Value Type : required from type float
    //public string? Email { get; set; } // Reference Type : Optional from type varchar(max)
    //public DateTime DateOfCreation { get; set; } // Value Type : required from type datetime2

    //2. Data Annotations : it Works as a data validation

    //[Table("Employees", Schema = "dbo")] // Table Name | Schema Name in Database
    //internal class Employee
    //{
    //    [Key] // Primary Key
    //    [DatabaseGenerated(DatabaseGeneratedOption.None)] // Identity(1,1) | None
    //    public int Id { get; set; }

    //    [Required] // Not Null
    //    [Column("EmpName", TypeName = "varchar")] // Column Name | Data Type
    //    [MaxLength(70)] // Size
    //    [StringLength(80), MinLength(10)] // Size
    //    public string? Name { get; set; }

    //    [Range(18, 65)] // Range Validation : Works as Check Constraint
    //    public int? Age { get; set; }

    //    [EmailAddress] // Email Validation : Example.come
    //    public string Email { get; set; }

    //    [Phone] // Phone Number Validation : +91-9999999999
    //    [DataType(DataType.PhoneNumber)] // Phone Number Validation : +91-9999999999
    //    public string PhoneNumber { get; set; }

    //    [Column(TypeName = "money")] // Data Type
    //    [DataType(DataType.Currency)] // Currency Validation : $
    //    public double Salary { get; set; }

    //    [NotMapped]/// Not Mapped in Database
    //    public double TotalSalary { get; set; }
    //}

    // Fluent APIs : 

    class Employee
    {
        public string EmpId { get; set; } 
        public string Name { get; set; }

        public int? Age { get; set; }
        public string Email { get; set; }

        public double Salary { get; set; }
        public DateTime DataOfCreation { get; set; }

      
        
    }
}
