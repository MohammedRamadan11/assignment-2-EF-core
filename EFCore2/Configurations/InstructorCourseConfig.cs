using EFCoreDemo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDemo.Configurations;
public class InstructorCourseConfig : IEntityTypeConfiguration<Course_inst>
{
    public void Configure(EntityTypeBuilder<Course_inst> builder)
    {
        builder.HasKey(ci => new { ci.CourseId, ci.InstructorId });
    }
}
