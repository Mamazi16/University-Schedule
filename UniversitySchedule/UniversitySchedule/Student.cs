using static UniversitySchedule.Code;
namespace UniversitySchedule
{
    public class Student : Person
    {
        public StudentCode Code { get; }
        public List<Course> Courses { get; } = new();
        public List<Teacher> Instructors { get; } = new();
        public List<double> Grades { get; } = new();
        public Student(StudentCode code, string firstName, string lastName)
            : base(firstName, lastName) { Code = code; }
        public double? GetGPA() =>
            Grades.Count == 0 ? null : Grades.Average();
    }
}
