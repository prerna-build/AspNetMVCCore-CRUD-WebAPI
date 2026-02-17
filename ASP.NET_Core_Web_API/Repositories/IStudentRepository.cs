using ASP.NET_Core_Web_API.Dto;
using ASP.NET_Core_Web_API.Models;

namespace ASP.NET_Core_Web_API.Repositories
{
    public interface IStudentRepository
    {
        List<Students> GetAllStudent();
        string AddStudent(StudentDto student);
        string UpdateStudent(StudentDtoUpdate student);
        string DeleteStudent(int studentId);
    }
}
