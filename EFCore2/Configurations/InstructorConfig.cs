using EFCoreDemo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDemo.Configurations;
public class InstructorConfig : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        //builder.HasOne(I => I.ManageDepartment).WithOne(D => D.Manager).IsRequired()
            //.HasForeignKey<Department>(D => D.ManagerId).OnDelete(DeleteBehavior.Cascade);

        //builder.HasOne(I => I.WorkForDepartment).WithMany(d => d.Instructors).IsRequired()
        //    .HasForeignKey(I => I.DepartmentId);
    }
}
