
using static School.Code;

namespace School
{
    public abstract class Person
    {
     public required NationalCode NationalCode {  get; init; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public override string ToString()=>
            $"{FirstName} {LastName} nt :{NationalCode}";
    }
}
