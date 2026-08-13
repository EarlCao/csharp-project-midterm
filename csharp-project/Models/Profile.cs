namespace StudentMVC.Models
{
    public class Profile
    {
        public string Name { get; set; }
        public string Course { get; set; }
        public int Age { get; set; }
        public string Hobby { get; set; }
        public string FavoriteSubject { get; set; }
        public string CareerGoal { get; set; }

        // Additional property
        public string Motto { get; set; }

        // Used by the Challenge
        public string SkillLevel { get; set; }
    }
}