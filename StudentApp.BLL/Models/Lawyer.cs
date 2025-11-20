namespace StudentApp.BLL.Models
{
    public class Lawyer
    {
        public string Name { get; set; }
        public bool HasInternship { get; set; }

        public string Practice()
        {
            if (HasInternship)
            {
                return $"{Name} практикується: виступає в суді на стажуванні.";
            }
            return $"{Name} не може практикуватися: треба знайти стажування.";
        }
    }
}