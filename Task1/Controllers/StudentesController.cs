using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Task1.model;
using System.Linq;

namespace Task1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentesController : ControllerBase
    {
        private static List<Student> Students = new List<Student>()
        {
            new Student{Id = 1, FirstName = "Mohammad", LastName = "Abualrob", PhoneNumber = "0599123456", Email = "mohammad@gmail.com"},
            new Student{Id = 2, FirstName = "Ahmad", LastName = "Nazzal", PhoneNumber = "0599876543", Email = "ahmad@gmail.com" }

        };
        [HttpGet]
        public List<Student> GetStudents() { return Students; }

        [HttpGet("{id}")]
        public Student GetStudent(int id) { return Students.FirstOrDefault(s=> s.Id==id); }
        [HttpPost]
        public void AddStudent(Student student)
        {
            Students.Add(student);
        }

        [HttpPut("{id}")]
        public void UpdateStudent(int id, Student newStudent)
        {
            Student student = Students.FirstOrDefault(s => s.Id == id);

            student.FirstName = newStudent.FirstName;
            student.LastName = newStudent.LastName;
            student.PhoneNumber = newStudent.PhoneNumber;
            student.Email = newStudent.Email;
        }

        [HttpDelete("{id}")]
        public void DeleteStudent(int id)
        {
            Student student = Students.FirstOrDefault(s => s.Id == id);

            Students.Remove(student);
        }
    }
}
