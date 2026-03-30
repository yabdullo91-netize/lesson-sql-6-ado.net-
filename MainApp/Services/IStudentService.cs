using System;
using MainApp.Models;

namespace MainApp.Services;

public interface IStudentService
{
    void AddStudent(Student student);
    List<Student> GetStudents();
    Student GetStudentById(int id);
    void Delete(int id);
    void Update(int id, int age);
}
