using MVCJoniel.Models;

namespace MVCJoniel.Services;

public class DemoStudentStore : IStudentStore
{
    private readonly object _gate = new();
    private int _nextId = 2;
    private readonly List<Student> _students = new() {
        new Student { 
            Id = 1,
            StudentNumber = "2024-02724-MN-1", 
            FirstName = "Ana",
            LastName = "Cruz",
            Email = "ana@example.com",
            Course = "Bachelor of Science in Computer Science"
        }
    };

    public IReadOnlyList<Student> GetAll() {
        lock (_gate)
            return _students.Select(Copy).ToList();
    }

    public Student? Find(int Id)
    {
        lock (_gate)
        {
            var student = _students.FirstOrDefault(s => s.Id == Id);
            return student is null ? null : Copy(student);
        }
    }

    public void Add(Student student)
    {
        lock (_gate)
        {
            var saved = Copy(student);
            saved.Id = _nextId++;
            _students.Add(saved);
            student.Id = saved.Id;
        }
    }

    private static Student Copy(Student student) => new Student {
        Id = student.Id,
        StudentNumber = student.StudentNumber,
        FirstName = student.FirstName,
        LastName = student.LastName,
        Email = student.Email,
        Course = student.Course
    };
}
