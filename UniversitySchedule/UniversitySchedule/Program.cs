// Tamrin University Schedule 
// MohamadReza Panahandeh

using UniversitySchedule;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var course1 = new Course("1", " Riazi01");
var course2 = new Course("2", "‌Programming");
var course3 = new Course("3", " English");

var teacher1 = new Teacher(TeacherCode.Create("12345678"), "Hamid", "Parvizi");
var teacher2 = new Teacher(TeacherCode.Create("87654321"), "Ali", "Hafezi");
var teacher3 = new Teacher(TeacherCode.Create("11223344"), "Alireza", "Beglari");

teacher1.TeachingCourses.AddRange(new[] { course1, course2 });
teacher2.TeachingCourses.Add(course2);
teacher3.TeachingCourses.Add(course3);
var student1 = new Student(StudentCode.Create("12345678901234"), "Mohamadreza", "Panahandeh"); 
var student2 = new Student(StudentCode.Create("23456789012345"), "Parsa", "Iraji");
var student3 = new Student(StudentCode.Create("34567890123456"), "Alireza", "Zanganeh");

student1.Courses.AddRange(new[] { course1, course2 });
student1.Instructors.AddRange(new[] { teacher1, teacher2 });
student1.Grades.AddRange(new[] { 13.0, 14.0 });

student2.Courses.AddRange(new[] { course2, course3 }); 
student2.Instructors.AddRange(new[] { teacher1, teacher3 });
student2.Grades.AddRange(new[] { 20.0, 14.0 });

student3.Courses.AddRange(new[] { course1, course3 }); 
student3.Instructors.AddRange(new[] { teacher1, teacher3 });
student3.Grades.AddRange(new[] { 16.0, 18.0 });

var gradeLookup = new Dictionary<(string studentCode, string courseId), double>();
FillGradeLookup(gradeLookup, student1);
FillGradeLookup(gradeLookup, student2);
FillGradeLookup(gradeLookup, student3);

var class1 = new ClassSession(ClassCode.Create("12345"), "Riazi01", "SaturDay", "08:00-10:00.a.m", teacher1, course1); 
class1.Students.AddRange(new[] { student1, student3 });
var class2 = new ClassSession(ClassCode.Create("54321"), "Programming", "TuseDay‌", "15:00-17:00.p.m", teacher2, course2); 
class2.Students.AddRange(new[] { student1, student2 }); 
var class3 = new ClassSession(ClassCode.Create("67890"), "English", "‌ThursDay", "10:00-12:00 .a.m", teacher3, course3);
class3.Students.AddRange(new[] { student2, student3 });

var students = new Dictionary<string, Student>
{
    [student1.Code.Value] = student1,
    [student2.Code.Value] = student2,
    [student3.Code.Value] = student3, 
};

var teachers = new Dictionary<string, Teacher>
{
    [teacher1.Code.Value] = teacher1,
    [teacher2.Code.Value] = teacher2,
    [teacher3.Code.Value] = teacher3, 
};

var classes = new Dictionary<string, ClassSession> 
{ 
    [class1.Code.Value] = class1,
    [class2.Code.Value] = class2, 
    [class3.Code.Value] = class3, 
};

static void ShowTeacher(Teacher t, Dictionary<string, Student> students)
{
    Console.WriteLine($"Teacher : {t.FirstName} {t.LastName} ({t.Code.Value})");

    foreach (var course in t.TeachingCourses)
    {
        Console.WriteLine($"- Lesson : {course.Name} [{course.CourseId}]");
 
        var enrolled = students.Values
            .Where(s =>
                s.Courses.Any(c => c.CourseId == course.CourseId) &&
                s.Instructors.Any(ins => ins.Code.Value == t.Code.Value))
            .ToList();

        if (enrolled.Count == 0)
        {
            Console.WriteLine("no student found");
            continue;
        }

        foreach (var st in enrolled)
            Console.WriteLine($"  • student : {st.FirstName} {st.LastName} ({st.Code.Value})");
    }
}

static void ShowClass(ClassSession cls, Dictionary<(string studentCode, string courseId), double> gradeLookup)
{
    Console.WriteLine($"class: {cls.ClassName} ({cls.Code.Value})");
    Console.WriteLine($"day: {cls.Day} | time: {cls.Time}");
    Console.WriteLine($"teacher: {cls.Teacher.FirstName} {cls.Teacher.LastName} ({cls.Teacher.Code.Value})");
    Console.WriteLine($"lesson: {cls.Course.Name} [{cls.Course.CourseId}]");

    Console.WriteLine(" present students :");
    if (cls.Students.Count == 0)
        Console.WriteLine("- no student found )");
    else
        foreach (var st in cls.Students)
            Console.WriteLine($"- {st.FirstName} {st.LastName} ({st.Code.Value})");

    var avg = cls.GetClassAverage(gradeLookup);
    Console.WriteLine($" class average : {(avg.HasValue ? avg.Value.ToString("0.00") : "unknown")}");
}


Console.WriteLine("enter a code : (for leave:exit)");
while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(input)) continue;
    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase)) 
        break;
    if (students.ContainsKey(input)) ShowStudent(students[input]);
    else if (teachers.ContainsKey(input)) ShowTeacher(teachers[input], students);
    else if (classes.ContainsKey(input)) ShowClass(classes[input], gradeLookup);
    else Console.WriteLine("invalid code.");
}
static void FillGradeLookup(Dictionary<(string studentCode, string courseId), double> lookup, Student s)
{
    for (int i = 0; i < s.Courses.Count; i++) 
        lookup[(s.Code.Value, s.Courses[i].CourseId)] = s.Grades[i];
}

static void ShowStudent(Student s)
{
    Console.WriteLine($"student: {s.FirstName} {s.LastName} ({s.Code.Value})");
    for (int i = 0; i < s.Courses.Count; i++)
    {
        Console.WriteLine($"- lesson: {s.Courses[i].Name} | teacher: {s.Instructors[i]} | grade: {s.Grades[i]}");
    }
    var gpa = s.GetGPA();
    Console.WriteLine($"student average : {(gpa.HasValue ? gpa.Value.ToString("0.00") : "unknown")}");
} 
        