using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication2.Models;

[Table("StudentCourse"), PrimaryKey(nameof(StudentId), nameof(CourseId))]
public class StudentCourse
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    
    [Column(TypeName = "decimal(2,1)")]
    public decimal? Grade { get; set; }

    [ForeignKey(nameof(StudentId))]
    public Student Student { get; set; } = null!;
    
    [ForeignKey(nameof(CourseId))]
    public Course Course { get; set; } = null!;
}