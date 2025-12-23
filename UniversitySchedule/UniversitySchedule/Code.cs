using System;
using System.Collections.Generic;
using System.Text;

namespace UniversitySchedule
{
    using System;
    using System.Linq;

    public abstract class Code
    {
        public string Value { get; }

        protected Code(string value, int length)
        {
            if (value.Length != length)
                throw new ArgumentException($"Code must have {length} digits");

            if (value.Distinct().Count() == 1)
                throw new ArgumentException("All digits cannot be the same");

            if (!value.All(char.IsDigit))
                throw new ArgumentException("Only integer numbers are allowed");

            Value = value;
        }

        public override string ToString() => Value;
    }

    public class StudentCode : Code
    {
        public const int Length = 14;
        private StudentCode(string value) : base(value, Length) { }

        public static StudentCode Create(string value) => new StudentCode(value);
    }

    public class TeacherCode : Code
    {
        public const int Length = 8;
        private TeacherCode(string value) : base(value, Length) { }

        public static TeacherCode Create(string value) => new TeacherCode(value);
    }

    public class ClassCode : Code
    {
        public const int Length = 5;
        private ClassCode(string value) : base(value, Length) { }

        public static ClassCode Create(string value) => new ClassCode(value);
    }

}
