using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Infrastructure;

public class DatabaseContext(DbContextOptions opt) : DbContext(opt)
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<StudentCourse> StudentCourses { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        
        /* Przykładowy opis tabelek w fluent api */
        // modelBuilder.Entity<Student>(opt =>
        // {
        //     opt.HasKey(e => e.Id);
        //     opt.ToTable("Student");
        //     
        //     opt.Property(e => e.FirstName).HasMaxLength(100);
        //     opt.Property(e => e.LastName).HasMaxLength(100);
        //     opt.Property(e => e.Pesel).HasColumnType("char(11)");
        //     opt.Property(e => e.Phone).HasColumnType("char(9)");
        // });
        //
        // modelBuilder.Entity<Course>(opt =>
        // {
        //     opt.HasKey(e => e.Id);
        //     opt.ToTable("Course"); // modelBuilder.Entity<Student>(opt =>
        // {
        //     opt.HasKey(e => e.Id);
        //     opt.ToTable("Student");
        //     
        //     opt.Property(e => e.FirstName).HasMaxLength(100);
        //     opt.Property(e => e.LastName).HasMaxLength(100);
        //     opt.Property(e => e.Pesel).HasColumnType("char(11)");
        //     opt.Property(e => e.Phone).HasColumnType("char(9)");
        // });
        //
        // modelBuilder.Entity<Course>(opt =>
        // {
        //     opt.HasKey(e => e.Id);
        //     opt.ToTable("Course");
        //
        //     opt.Property(e => e.Name).HasMaxLength(100);
        // });
        //
        // modelBuilder.Entity<StudentCourse>(opt =>
        // {
        //     opt.HasKey(e => new { e.StudentId, e.CourseId });
        //     opt.ToTable("StudentCourse");
        //     
        //     opt.Property(e => e.Grade).HasColumnType("decimal(2,1)");
        //     
        //     opt.HasOne(s => s.Student).WithMany(s => s.StudentCourses).HasForeignKey(s => s.StudentId);
        //     opt.HasOne(s => s.Course).WithMany(s => s.StudentCourses).HasForeignKey(s => s.CourseId);
        // });
        //
        //     opt.Property(e => e.Name).HasMaxLength(100);
        // });
        //
        // modelBuilder.Entity<StudentCourse>(opt =>
        // {
        //     opt.HasKey(e => new { e.StudentId, e.CourseId });
        //     opt.ToTable("StudentCourse");
        //     
        //     opt.Property(e => e.Grade).HasColumnType("decimal(2,1)");
        //     
        //     opt.HasOne(s => s.Student).WithMany(s => s.StudentCourses).HasForeignKey(s => s.StudentId);
        //     opt.HasOne(s => s.Course).WithMany(s => s.StudentCourses).HasForeignKey(s => s.CourseId);
        // });

        modelBuilder.Entity<Student>().HasData([
            new Student
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Pesel = "12345678911",
                Phone = null
            }
        ]);

        modelBuilder.Entity<Course>().HasData([
            new Course
            {
                Id = 1,
                Name = "Course 1",
            },
            new Course
            {
                Id = 2,
                Name = "Course 2",
            }
        ]);

        modelBuilder.Entity<StudentCourse>().HasData([
            new StudentCourse
            {
                StudentId = 1,
                CourseId = 1,
            },
            new StudentCourse
            {
                StudentId = 1,
                CourseId = 2,
                Grade = 4.5m
            }
        ]);
    }
}