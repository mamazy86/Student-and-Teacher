
using static School.Code;

namespace School
{
    public class Teacher : Person
    {
        public required TeacherCode TeacherCode { get; init; }
        public override string ToString() =>
            base.ToString() + $"tc :{TeacherCode}";
    }
}
