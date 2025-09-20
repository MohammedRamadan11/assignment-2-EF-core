using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDemo.Models;
public class Instructor
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public double bonus { get; set; }
    public double Salary { get; set; }
    public string Address { get; set; } 
    public double HourRate { get; set; }
    // Relationships

    [InverseProperty(nameof(Department.Manager))]
    public Department ManageDepartment { get; set; }


    [ForeignKey(nameof(WorkForDepartment))]
    public int? DepartmentId { get; set; } 


    [InverseProperty(nameof(Department.Instructors))]
    public Department WorkForDepartment { get; set; }
    
    public ICollection<Course_inst> course_Insts { get; set; } = new HashSet<Course_inst>();



}
