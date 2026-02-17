using ASP.NET_Core_Web_API.Dto;
using ASP.NET_Core_Web_API.Models;
using ASP.NET_Core_Web_API.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASP.NET_Core_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;

        public SchoolController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        [HttpGet("GetAllStudent")]
        public IActionResult GetAllStudent()
        {
            var students = _studentRepository.GetAllStudent();
            return Ok(students);
        }

        [HttpPost("AddStudent")]
        public IActionResult AddStudent([FromBody] StudentDto student)
        {
            var result = _studentRepository.AddStudent(student);
            return Ok(result);
        }

        [HttpPut("UpdateStudent")]
        public IActionResult UpdateStudent([FromBody] StudentDtoUpdate student)
        {
            var result = _studentRepository.UpdateStudent(student);
            return Ok(result);
        }

        [HttpDelete("DeleteStudent/{studentId}")]
        public IActionResult DeleteStudent(int studentId)
        {
            var result = _studentRepository.DeleteStudent(studentId);
            return Ok(result);
        }
    }
}
