using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using StudentApp.BLL.Services;
using StudentApp.BLL.Models;
using StudentApp.DAL.Repositories;

class Program
{
    static void Main(string[] args)
    {
        string path = "students.json";
        if (!File.Exists(path))
        {
            var dummyData = new List<Student>
            {
                new Student { Surname = "Bond", Name = "James", Course = 5, ServedInArmy = true, MilitaryTicketNumber = "007" },
                new Student { Surname = "Doe", Name = "John", Course = 3, ServedInArmy = false }
            };
            File.WriteAllText(path, JsonConvert.SerializeObject(dummyData));
        }

        var repo = new FileStudentRepository(path);
        var service = new StudentService(repo);

        Console.WriteLine("--- Lab 5 ---");
        var veterans = service.GetFifthYearArmyVeterans();
        foreach (var s in veterans)
        {
            Console.WriteLine($"Студент {s.Surname}: Служив, 5 курс.");
            Console.WriteLine(s.RecitePoem());
        }
        Console.WriteLine();

        Console.WriteLine("--- Lab 5 ---");

        var player = new FootballPlayer { Name = "Sheva", HasBall = true };
        Console.WriteLine($"[Футболіст] {player.Practice()}");
        
        var playerNoBall = new FootballPlayer { Name = "Rookie", HasBall = false };
        Console.WriteLine($"[Футболіст] {playerNoBall.Practice()}");

        var lawyer = new Lawyer { Name = "Goodman", HasInternship = true };
        Console.WriteLine($"[Адвокат] {lawyer.Practice()}");

        var lawyerNoWork = new Lawyer { Name = "StudentLawyer", HasInternship = false };
        Console.WriteLine($"[Адвокат] {lawyerNoWork.Practice()}");
    }
}