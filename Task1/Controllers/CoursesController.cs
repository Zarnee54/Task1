using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Task1.model;
using System.Linq;


namespace Task1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private static List<Course> courses = new List<Course>()
        {
            new Course { Id = 1, Name = "C#", Code = "CS101", Hours = 3 },
            new Course { Id = 2, Name = "Database", Code = "DB201", Hours = 3 }
        };
        [HttpGet]
        public List<Course> GetCourses()
        {
            return courses;
        }
        [HttpGet("{id}")]
        public Course GetCourse(int id)
        {
            return courses.FirstOrDefault(c => c.Id == id);
        }

        [HttpPost]
        public void AddCourse(Course course)
        {
            courses.Add(course);
        }

        [HttpPut("{id}")]
        public void UpdateCourse(int id, Course newCourse)
        {
            Course course = courses.FirstOrDefault(c => c.Id == id);

            course.Name = newCourse.Name;
            course.Code = newCourse.Code;
            course.Hours = newCourse.Hours;
        }

        [HttpDelete("{id}")]
        public void DeleteCourse(int id)
        {
            Course course = courses.FirstOrDefault(c => c.Id == id);

            courses.Remove(course);
        }
    }
}
