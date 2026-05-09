using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models;

[Table("Student")]
public class Student
{
    [Key]
    public int Id { get; set; }
    
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;
    
    [Column(TypeName = "char(11)")]
    public string Pesel { get; set; } = string.Empty;
    
    [Column(TypeName = "char(9)")]
    public string? Phone { get; set; }

    public IEnumerable<StudentCourse> StudentCourses { get; set; } = [];
}

