using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace First_Project.Models
{
    public class InstructorBL
    {
        List<Instructor> instructors;
        Context context = new Context();
        public InstructorBL()
        {
          
        }
        public List<Instructor> GetAllInstructors()
        {
            return context.Instructors.ToList(); 
        }

        public Instructor GetInstructorsById(int id)
        {
            return context.Instructors
                .Include(i => i.Department)
                .Include(i => i.Course)
              .FirstOrDefault(i => i.Id == id);
        }


   

    }
}
