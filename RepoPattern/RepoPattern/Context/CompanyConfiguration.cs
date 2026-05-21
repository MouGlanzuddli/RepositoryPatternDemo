using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepoPattern.Model;

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    // Define IDs as static so they can be referenced easily by the EmployeeConfiguration
    public static Guid Company1Id = new Guid("c9d4c053-49b6-410c-bc78-2d54a9991870");
    public static Guid Company2Id = new Guid("3d490a70-94ce-4d15-9494-5248280c2ce3");

    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.HasData
        (
            new Company
            {
                Id = Company1Id,
                Name = "IT_Solutions Ltd",
                Address = "583 Wall Dr. Gwynn Oak, MD 21207",
                Country = "USA"
            },
            new Company
            {
                Id = Company2Id,
                Name = "Admin_Solutions Ltd",
                Address = "312 Forest Avenue, BF 923",
                Country = "USA"
            }
        );
    }
}