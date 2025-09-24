using EFCore01.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore01.configurations
{
    internal class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> E)
        {

            //E.HasKey(e => new {EmpId = e.EmpId, EmpName = e.Name});// Composite Key.
            E.HasKey(e => e.EmpId);
            E.Property(e => e.Name)
                .IsRequired().HasColumnType("varchar")
                .HasMaxLength(70)
                .HasColumnName("EmpName");
            E.Property(e => e.Age)
                .IsRequired(false);
            E.Property(e => e.Salary).HasColumnType("money");

            //modelBuilder.Entity<Employee>().Property(e => e.DataOfCreation)
            //    .HasDefaultValue(DateTime.Now);
            E.Property(e => e.DataOfCreation)
               .HasDefaultValueSql("GETDATE()");
        }
    }
}
