using static UniversitySchedule.Code;
namespace UniversitySchedule
{
    public class Teacher : Person
    {
        public TeacherCode Code { get; }
        public List<Course> TeachingCourses { get; } = new();
        public Teacher(TeacherCode code, string firstName, string lastName)
            : base(firstName, lastName) { Code = code; }
    }  
}
