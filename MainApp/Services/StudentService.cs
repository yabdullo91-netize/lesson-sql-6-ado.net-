using System;
using System.Collections.Generic; // Обязательно для List
using MainApp.Data;
using MainApp.Models;
using Npgsql;

namespace MainApp.Services;

public class StudentService : IStudentService
{
    private readonly ApplicationDbContext context = new();

    public void AddStudent(Student student)
    {
        using var conn = context.Connect();
        conn.Open();
        var query = $"insert into students(first_name, last_name, age, phone) " +
                    $"values('{student.FirstName}', '{student.LastName}', {student.Age}, '{student.PhoneNumber}')";
        
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var conn = context.Connect();
        conn.Open();
        // Исправлено: опечатка 'dalete' -> 'delete'
        var cmd = new NpgsqlCommand($"delete from students where id = {id}", conn);
        cmd.ExecuteNonQuery();
    }

    public Student GetStudentById(int id)
    {
        using var conn = context.Connect();
        conn.Open();
        var cmd = new NpgsqlCommand($"select * from students where id = {id}", conn);
        using var data = cmd.ExecuteReader();
        
        var student = new Student();
        if (data.Read())
        {
            student.Id = data.GetInt32(0);
            student.FirstName = data.GetString(1);
            student.LastName = data.GetString(2);
            student.Age = data.GetInt32(3);
            student.PhoneNumber = data.IsDBNull(4) ? "" : data.GetString(4);
        }
        return student;
    }

    public List<Student> GetStudents()
    {
        using var conn = context.Connect();
        conn.Open();
        var cmd = new NpgsqlCommand("select * from students", conn);
        using var data = cmd.ExecuteReader();
        
        var students = new List<Student>();
        while (data.Read())
        {
            students.Add(new Student()
            {
                Id = data.GetInt32(0),
                FirstName = data.GetString(1),
                LastName = data.GetString(2),
                Age = data.GetInt32(3),
                PhoneNumber = data.IsDBNull(4) ? "" : data.GetString(4)
            });
        }
        return students;
    }

    public void Update(int id, int age)
    {
        using var conn = context.Connect();
        conn.Open();
        // Исправлено: колонка 'age' в базе с маленькой буквы
        var cmd = new NpgsqlCommand($"update students set age = {age} where id = {id}", conn);
        cmd.ExecuteNonQuery();
    }
}
