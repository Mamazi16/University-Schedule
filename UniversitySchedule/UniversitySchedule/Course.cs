using static UniversitySchedule.Code;

namespace UniversitySchedule
{
    public class Course
    {
        public string CourseId { get; }
        public string Name { get; }
        public Course(string id, string name)
        { CourseId = id; Name = name; }
        public override string ToString() =>
            $"{Name} ({CourseId})";
    }
}
