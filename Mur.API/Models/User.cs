namespace Mur.API.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = "";
        public string PwdHash { get; set; } = "";
        public string AvatarPath { get; set; } = "";
        public List<UserCourse> UserCourses { get; set; } = new();
    }
}