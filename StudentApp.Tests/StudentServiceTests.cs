using Xunit;
using Moq;
using System.Collections.Generic;
using StudentApp.BLL.Services;
using StudentApp.BLL.Interfaces;
using StudentApp.BLL.Models;

public class StudentServiceTests
{
    [Fact]
    public void GetFifthYearArmyVeterans_ReturnsOnlyMatchingStudents()
    {
        var mockRepo = new Mock<IStudentRepository>();
        mockRepo.Setup(repo => repo.GetAllStudents()).Returns(new List<Student>
        {
            new Student { Name = "Ivan", Course = 5, ServedInArmy = true },
            new Student { Name = "Petro", Course = 5, ServedInArmy = false },
            new Student { Name = "Oleg", Course = 2, ServedInArmy = true }
        });

        var service = new StudentService(mockRepo.Object);

        var result = service.GetFifthYearArmyVeterans();

        Assert.Single(result);
        Assert.Equal("Ivan", result[0].Name);
    }

    [Fact]
    public void RecitePoem_ReturnsCorrectPoem()
    {
        var student = new Student { Surname = "Testov" };
        Assert.Contains("Реве та стогне", student.RecitePoem());
    }
}