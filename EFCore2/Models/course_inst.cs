using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDemo.Models;
public class Course_inst
{
    public int CourseId { get; set; }
    public int InstructorId { get; set; }
    public string? Evaluate { get; set; }
}
