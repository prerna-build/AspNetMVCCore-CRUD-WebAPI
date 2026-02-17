using ASP.NET_Core_Web_API.Dto;
using ASP.NET_Core_Web_API.Models;
using System.Security.Cryptography.Xml;

namespace ASP.NET_Core_Web_API.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public List<Students> GetAllStudent()
        {
            return _context.students.ToList();
        }

        public string AddStudent(StudentDto student)
        {
            _context.students.Add(new Students
            {
                StudentName = student.StudentName,
                Class = student.Class,
                Age = student.Age,
                City = student.City,
                Email = student.Email,
                FatherName = student.FatherName,
                MotherName = student.MotherName,
                DOB = student.DOB
            });

            _context.SaveChanges();
            return "Student Added Successfully.";
        }

        public string UpdateStudent(StudentDtoUpdate student)
        {
            var data = _context.students.FirstOrDefault(x => x.Id == student.Id);
            data.Age = student.Age;
            data.StudentName = student.StudentName;
            data.City = student.City;
            data.Email = student.Email;
            data.FatherName = student.FatherName;
            data.MotherName = student.MotherName;
            data.DOB = student.DOB;

            _context.students.Update(data);
            _context.SaveChanges();
            return "Student Updated Successfully";
        }

        public string DeleteStudent(int studentId)
        {
            var data = _context.students.FirstOrDefault(x => x.Id == studentId);
            _context.students.Remove(data);
            _context.SaveChanges();
            return "Student Removed Successfully";
        }
    }
}
