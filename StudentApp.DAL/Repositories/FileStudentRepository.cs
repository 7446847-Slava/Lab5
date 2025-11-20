using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using StudentApp.BLL.Interfaces;
using StudentApp.BLL.Models;

namespace StudentApp.DAL.Repositories
{
    public class FileStudentRepository : IStudentRepository
    {
        private readonly string _filePath;

        public FileStudentRepository(string filePath)
        {
            _filePath = filePath;
        }

        public List<Student> GetAllStudents()
        {
            if (!File.Exists(_filePath)) return new List<Student>();

            var json = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<Student>>(json) ?? new List<Student>();
        }
    }
}