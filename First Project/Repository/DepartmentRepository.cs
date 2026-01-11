namespace First_Project.Repository
{
    public class DepartmentRepository : IDepartmentRepository
    {
        Context context;//= new Context();

        public DepartmentRepository(Context context)
        {
            this.context = context;
        }

        public List<Department> GetAll()
        {
            return context.Departments.ToList();
        }
        public Department GetById(int id)
        {
            return context.Departments.FirstOrDefault(c => c.Id == id);

        }

        public void Insert(Department NewDep)
        {
            context.Departments.Add(NewDep);
            context.SaveChanges();
        }
        public void Delete(int id)

        {
            Department departmentFromDb = GetById(id);
            context.Departments.Remove(departmentFromDb);
        }
        public void Edit( Department NewDep)
        {
            Department departmentFromDb = GetById(NewDep.Id);
            departmentFromDb.Name = NewDep.Name;
            departmentFromDb.Manager = NewDep.Manager;
            departmentFromDb.Instructors = NewDep.Instructors;
            departmentFromDb.Courses = NewDep.Courses;
            departmentFromDb.Trainees = NewDep.Trainees;
            context.SaveChanges();


        }
        public void Save()
        {
            context.SaveChanges();
        }
    }
}
