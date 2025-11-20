using System;
using System.Collections.Generic;
using System.Linq;
using StudentApp.BLL.Interfaces;
using StudentApp.BLL.Models;

namespace StudentApp.BLL.Services
{
    public class StudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public List<Student> GetFifthYearArmyVeterans()
        {
            var students = _repository.GetAllStudents();
            return students
                .Where(s => s.Course == 5 && s.ServedInArmy)
                .ToList();
        }

        public bool GraduateStudent(Student student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));

            if (student.Course >= 5)
            {
                return true;
            }
            return false;
        }
    }
}