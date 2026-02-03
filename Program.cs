using School;
using static School.Code;
Student student01 = new Student()
{
    FirstName = "Parsa",
    LastName = "Iraji",
    StudentCode= StudentCode.Create("04138708815010"),
    NationalCode = NationalCode.Create("0151430891"),
};
Student student02 = new Student()
{
    FirstName = "Hegel",
    LastName = "Marx",
    NationalCode = NationalCode.Create("0151434050"),
    StudentCode = StudentCode.Create("04137597407010")
};
Teacher teacher01 = new Teacher()
{
    FirstName = "Cinder",
    LastName = "Allah",
    NationalCode = NationalCode.Create("0057468974"),
    TeacherCode = TeacherCode.Create("22417889")
};
List<Person> People=new List<Person>()
{
    student01,student02,teacher01
};
foreach(var person in People)
{
    Console.WriteLine(person);
}
