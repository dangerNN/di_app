using di_app.Models;
using di_app.Services;
using Microsoft.AspNetCore.Mvc;

namespace di_app.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public JsonResult GetAll()
        {
            var students = _studentService.GetStudents();
            return Json(students);
        }

        [HttpGet("{id}")]
        public JsonResult Get(int id)
        {
            return Json(_studentService.GetStudentById(id));
        }

        [HttpPost]
        public JsonResult Add([FromBody] Student student)
        {
            var result = _studentService.AddStudent(student);
            if (result != null)
            {
                return Json(result);
            }
            return Json(new { Message = "Ошибка при добавлении студента." });
        }

        [HttpPut("{id}")]
        public IActionResult Edit(int id, [FromBody] Student student)
        {
            var result = _studentService.EditStudent(id, student);
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest(new { Message = "Студент не найден." });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _studentService.DeleteStudent(id);
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest(new { Message = "Студент не найден." });
        }
    }
}