using di_app.Models;
using Microsoft.EntityFrameworkCore;

namespace di_app.Services
{
    public interface IStudentService
    {
        IEnumerable<Student> GetStudents();
        Student? GetStudentById(int id);
        Student? AddStudent(Student student);
        Student? EditStudent(int id, Student student);
        Student? DeleteStudent(int id);
    }

    public class StudentService : IStudentService
    {
        private readonly BooksContext _context;

        public StudentService(BooksContext context)
        {
            _context = context;
        }

        public IEnumerable<Student> GetStudents()
        {
            return _context.Students.Include(s => s.Books).ToList();
        }

        public Student? GetStudentById(int id)
        {
            return _context.Students.Include(s => s.Books).FirstOrDefault(x => x.Id == id);
        }

        public Student? AddStudent(Student student)
        {
            if (student == null) return null;

            _context.Students.Add(student);
            _context.SaveChanges();
            return student;
        }

        public Student? EditStudent(int id, Student student)
        {
            Student? oldStudent = _context.Students.FirstOrDefault(x => x.Id == id);

            if (oldStudent == null) return null;

            oldStudent.Name = student.Name;

            _context.SaveChanges();
            return oldStudent;
        }

        public Student? DeleteStudent(int id)
        {
            Student? student = _context.Students.FirstOrDefault(x => x.Id == id);

            if (student == null) return null;

            _context.Students.Remove(student);
            _context.SaveChanges();
            return student;
        }
    }
}