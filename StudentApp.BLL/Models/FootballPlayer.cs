namespace StudentApp.BLL.Models
{
    public class FootballPlayer
    {
        public string Name { get; set; }
        public bool HasBall { get; set; }

        public string Practice()
        {
            if (HasBall)
            {
                return $"{Name} тренується: веде м'яч та забиває гол!";
            }
            return $"{Name} не може тренуватися: немає м'яча.";
        }
    }
}