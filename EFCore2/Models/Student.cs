using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDemo.Models;
//[Table("students")]
public class Student
{
    public int Id { get; set; }
    public string? FName { get; set; }
    public string? LName { get; set; }
    public int? Age { get; set; }
    public string? Address { get; set; }

    // Relationships
    [ForeignKey(nameof(Department))]
    public int? DepartmentId { get; set; }
    public Department Department { get; set; }

    public ICollection<Stud_Course> Stud_Courses { get; set; } = new HashSet<Stud_Course>();

}
