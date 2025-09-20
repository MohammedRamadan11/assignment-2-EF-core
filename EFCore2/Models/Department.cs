using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDemo.Models;
public class Department
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public DateTime HiringDate { get; set; }

    // Relationships

    public ICollection<Student> Students { get; set; } = new HashSet<Student>();

    [ForeignKey(nameof(Manager))]
    public int? ManagerId { get; set; } // FK
    public Instructor Manager { get; set; }


    [InverseProperty(nameof(Instructor.WorkForDepartment))]
    public ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();

}
