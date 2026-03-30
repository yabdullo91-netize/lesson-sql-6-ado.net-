

// using System.Security.Cryptography;
// using MainApp.Models;
// using MainApp.Services;

// var service = new StudentService();
// var student = new Student()
// {
//     FirstName = "Nosir",
//     LastName = "Khusrav",
//     Age = 100,
//     PhoneNumber = "101"
// };
// service.AddStudent(student);


// var students = service.GetStudents();
// foreach (var item in students)
// {
//     System.Console.WriteLine($"{item.FirstName} {item.LastName}  {item.Age} {item.PhoneNumber}" );
// }




using System.Security.Cryptography;
using MainApp.Models;
using MainApp.Services;

var service = new GroupeService();
var groupe = new Groupe()
{
    group_name = "Nosir",
    price = 12456,
    max_students = 100,
};
service.AddGroupe(groupe);


var groupes = service.GetGroupes();
foreach (var item in groupes)
{
    System.Console.WriteLine($"{item.group_name} {item.price} {item.max_students}" );
}
