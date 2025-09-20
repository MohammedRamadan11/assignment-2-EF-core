using EFCoreDemo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDemo.Configurations;
public class StudentCourseConfig : IEntityTypeConfiguration<Stud_Course>
{
    public void Configure(EntityTypeBuilder<Stud_Course> builder)
    {
        builder.HasKey(sc => new { sc.StudentId, sc.CourseId });
    }
}
