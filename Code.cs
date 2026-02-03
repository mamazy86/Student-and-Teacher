using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace School
{
    public abstract class Code
    {
    public string? Value { get; }
        protected Code(string value,int length)
        {
            if (Value?.Length != length)
                throw new ArgumentException($"Code must have {length} digits");
            if (value.Distinct().Count() == 1)
                throw new ArgumentException("all digits cannot have the same number");
            if (!value.All(char.IsDigit))
                throw new ArgumentException("only integer numbers are allowed");
            Value = value;
        }
        public override string? ToString() => Value;
        public sealed class NationalCode : Code
        {
            public const int Length = 10;
            private NationalCode(string value)
             : base(value, Length) { }
            public static NationalCode Create(string value) => new(value);
        }
        public sealed class StudentCode : Code
        {
            public const int Length = 14;
            private StudentCode(string value)
             : base(value, Length){ }
            public static StudentCode Create(string value)=>new(value);
        }
        public sealed class TeacherCode : Code
        {
            public const int Length = 8;
            private TeacherCode(string value)
             : base(value, Length) { }
            public static TeacherCode Create(string value) => new(value);
        }

    }
}

