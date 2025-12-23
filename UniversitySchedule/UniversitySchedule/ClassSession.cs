using static UniversitySchedule.Code;

namespace UniversitySchedule
{
    public class ClassSession
    {
        public ClassCode Code { get; }
        public string ClassName { get; }
        public string Day { get; }
        public string Time { get; }
        public Teacher Teacher { get; }
        public Course Course { get; }
        public List<Student> Students { get; } = new();
        public ClassSession(ClassCode code, string className, string day, string time, Teacher teacher, Course course)
        { Code = code; ClassName = className; Day = day; Time = time; Teacher = teacher; Course = course; }
        public double? GetClassAverage(Dictionary<(string studentCode, string courseId), double> gradeLookup)
        {
            var grades = new List<double>(); foreach (var st in Students)
            {
                var key = (st.Code.Value, Course.CourseId);
                if (gradeLookup.TryGetValue(key, out var g)) grades.Add(g);
            }
            return grades.Count == 0 ? null : grades.Average();
        }
    }
}
