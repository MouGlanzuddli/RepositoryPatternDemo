using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepoPattern.Model;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasData
        (
            new Employee
            {
                Id = Guid.NewGuid(),
                Name = "Sam Raiden",
                Age = 26,
                Position = "Software Developer",
                CompanyId = CompanyConfiguration.Company1Id // Links to IT_Solutions Ltd
            },
            new Employee
            {
                Id = Guid.NewGuid(),
                Name = "Jana McNeil",
                Age = 30,
                Position = "Data Analyst",
                CompanyId = CompanyConfiguration.Company1Id // Links to IT_Solutions Ltd
            },
            new Employee
            {
                Id = Guid.NewGuid(),
                Name = "Kane Miller",
                Age = 35,
                Position = "Administrator",
                CompanyId = CompanyConfiguration.Company2Id // Links to Admin_Solutions Ltd
            }
        );
    }
}