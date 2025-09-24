using EFCore01.configurations;
using EFCore01.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore01.Contexts
{
    internal class APPDbContext : DbContext // Microsoft.EntityFrameWorkCore
    {


        public APPDbContext() : base()
        {

        }

        protected   override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
        }

        #region MyRegion
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    ////modelBuilder.Entity<Employee>().HasKey("EmpId");
        //    ////modelBuilder.Entity<Employee>().HasKey(nameof(Employee.EmpId))
        //    //modelBuilder.Entity<Employee>().HasKey(e => e.EmpId);
        //    //modelBuilder.Entity<Employee>().Property(e => e.Name)
        //    //    .IsRequired().HasColumnType("varchar")
        //    //    .HasMaxLength(70)
        //    //    .HasColumnName("EmpName");
        //    //modelBuilder.Entity<Employee>().Property(e => e.Age)
        //    //    .IsRequired(false);
        //    //modelBuilder.Entity<Employee>().Property(e => e.Salary).HasColumnType("money");

        //    ////modelBuilder.Entity<Employee>().Property(e => e.DataOfCreation)
        //    ////    .HasDefaultValue(DateTime.Now);
        //    //modelBuilder.Entity<Employee>().Property(e => e.DataOfCreation)
        //    //   .HasDefaultValueSql("GETDATE()");

        //    modelBuilder.Entity<Employee>(E =>
        //    {
        //        E.HasKey(e => e.EmpId);
        //        E.Property(e => e.Name)
        //            .IsRequired().HasColumnType("varchar")
        //            .HasMaxLength(70)
        //            .HasColumnName("EmpName");
        //        E.Property(e => e.Age)
        //            .IsRequired(false);
        //       E.Property(e => e.Salary).HasColumnType("money");

        //        //modelBuilder.Entity<Employee>().Property(e => e.DataOfCreation)
        //        //    .HasDefaultValue(DateTime.Now);
        //        E.Property(e => e.DataOfCreation)
        //           .HasDefaultValueSql("GETDATE()");
        //    });
        //} 
        #endregion
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = .; Database = DB1; Trusted_Connection = True; TrustServerCertificate = True");
        }

        public DbSet<Employee> Employee { get; set; }
    }
}
