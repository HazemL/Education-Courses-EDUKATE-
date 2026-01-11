using System.ComponentModel.DataAnnotations.Schema;

public class InstructorWithDepartmentesAndCoursesViewModel
{
    public int Id { get; set; }
    public string? Name { get; set; }

    public IFormFile? ImageFile { get; set; }

    public string? Image { get; set; }

    public int Salary { get; set; }
    public string? Address { get; set; }

    public int DepartmentID { get; set; }
    public int CourseID { get; set; }

    [NotMapped] // ✅ عشان EF ما يعتبرهاش جزء من الجدول
    public List<Department>? departmentsList { get; set; }

    [NotMapped]
    public List<Course>? CoursesList { get; set; }
}
