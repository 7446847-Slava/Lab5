namespace StudentApp.BLL.Models
{
    public class Student
    {
        public string Surname { get; set; }
        public string Name { get; set; }
        public int Course { get; set; }
        public string StudentTicket { get; set; }
        public bool ServedInArmy { get; set; }
        public string MilitaryTicketNumber { get; set; }

        public string RecitePoem()
        {
            return $"Студент {Surname} декламує: 'Реве та стогне Дніпр широкий...'";
        }
    }
}