
namespace First_Project.Repository
{
    public class CourseFromMemoryRepository : ICourseRepository
    {
        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public void Edit(Course NewCourse)
        {
            throw new NotImplementedException();
        }

        public List<Course> GetAll()
        {
            List<Course> list = new List<Course>();
            list.Add(new Course() { Id = 1, Name = "Math", Degree = 100, Mindegree = 50, Hours = 9, DepartmentID = 2 });
            list.Add(new Course() { Id = 2, Name = "Science", Degree = 100, Mindegree = 50, Hours = 9, DepartmentID = 1 });
            return list;
        }

        public Course GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Insert(Course NewCourse)
        {
            throw new NotImplementedException();
        }

        public void Save()
        {
            throw new NotImplementedException();
        }
    }
}
