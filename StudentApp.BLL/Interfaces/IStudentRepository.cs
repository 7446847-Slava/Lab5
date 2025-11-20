using System.Collections.Generic;
using StudentApp.BLL.Models;

namespace StudentApp.BLL.Interfaces
{
    public interface IStudentRepository
    {
        List<Student> GetAllStudents();
    }
}