using Microsoft.EntityFrameworkCore;

namespace First_Project.Repository;

public class CourseRepository: ICourseRepository
{
    Context context;//= new Context();
    public CourseRepository(Context _context)
    {
        context = _context;
    }
    public List<Course> GetAll()
    {
        return context.Courses.Include(c => c.Department)
                  .ToList();
    }
    public Course GetById(int id)
    {
        return  context.Courses
        .Include(c => c.Department)
        .FirstOrDefault(c => c.Id == id);

    }

    public void Insert(Course NewCourse)
    {
        context.Courses.Add(NewCourse);
     
        Save();
    }
    public void Delete(int id)
    
    {
        Course courseFromDb = GetById(id);
        context.Courses.Remove(courseFromDb);
        Save();
    }
    public void Edit(Course NewCourse)
    {
        Course courseFromDb = GetById(NewCourse.Id);
        courseFromDb.Name = NewCourse.Name;
        courseFromDb.Degree = NewCourse.Degree;
        courseFromDb.Mindegree = NewCourse.Mindegree;
        courseFromDb.Hours = NewCourse.Hours;
        courseFromDb.DepartmentID = NewCourse.DepartmentID;
        Save();


    }
    public void Save()
    {
        context.SaveChanges();
    }
}
