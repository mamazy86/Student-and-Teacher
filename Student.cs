
using static School.Code;

namespace School
{
    public class Student : Person 
    {
        public required StudentCode StudentCode {  get; init; }
        public override string ToString()=>
            base.ToString() + $" st :{StudentCode}";
    }


}

