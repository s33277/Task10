using StudentPanel.Shared.DTOs;

namespace StudentPanel.Api.Data;

public class DataStore
{
    public static List<StudentDto> Students { get; set; } = new()
    {
        new StudentDto
        {
            Id = 1, IndexNumber = "s33277", Email = "s33277@pjwstk.edu.pl", FirstName = "Anastasiia",
            LastName = "Tumka", Semester = 4
        },
        new StudentDto
        {
            Id = 2, IndexNumber = "s33268", Email = "s33268@pjwstk.edu.pl", FirstName = "Alisa", LastName = "Tokarenko", Semester = 4
        }
    };

    public static List<CourseDto> Courses { get; set; } = new()
    {
        new CourseDto { Id = 1, Name = "APBD", Ects = 6 },
        new CourseDto { Id = 2, Name = "TPO", Ects = 6 },
        new CourseDto { Id = 3, Name = "PRI", Ects = 5 }
    };

    public static List<StudentCourseDto> StudentCourses { get; set; } = new()
    {
        new StudentCourseDto { StudentId = 1, CourseId = 1, AssignedAt = DateTime.Now.AddDays(-20) },
        new StudentCourseDto { StudentId = 1, CourseId = 2, AssignedAt = DateTime.Now.AddDays(-10) },
        new StudentCourseDto { StudentId = 2, CourseId = 2, AssignedAt = DateTime.Now.AddDays(-5) }
    };
}