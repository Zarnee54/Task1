using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Task1.model;
using System.Linq;

namespace Task1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeachersController : ControllerBase
    {
        private static List<Teacher> Teachers = new List<Teacher>()
        {
            new Teacher{Id = 1,FirstName = "Ali",LastName = "Saleh",PhoneNumber = "0599111111",Email = "ali@gmail.com"},
            new Teacher{Id = 2,FirstName = "Sara",LastName = "Khaled",PhoneNumber = "0599222222",Email = "sara@gmail.com"}
        };

        [HttpGet]
        public List<Teacher> GetTeachers() {return Teachers;}
        [HttpGet("{id}")]
        public Teacher GetTeacher(int id) {
            return Teachers.FirstOrDefault(t => t.Id == id);
        }
        [HttpPost]
        public void AddTeacher(Teacher teacher)
        {
            Teachers.Add(teacher);
        }
        [HttpPut("{id}")]
        public void UpdateTeacher(int id, Teacher teacher)
        {
            Teacher oldTeacher = Teachers.FirstOrDefault(t => t.Id == id);

            oldTeacher.FirstName = teacher.FirstName;
            oldTeacher.LastName = teacher.LastName;
            oldTeacher.PhoneNumber = teacher.PhoneNumber;
            oldTeacher.Email = teacher.Email;
        }
        [HttpDelete("{id}")]
        public void DeleteTeacher(int id)
        {
            Teacher teacher = Teachers.FirstOrDefault(t => t.Id == id);

            Teachers.Remove(teacher);
        }
    }
}
