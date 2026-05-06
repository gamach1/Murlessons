namespace Mur.API.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Descr { get; set; } = "";
        public string LessonUrl { get; set; } = "";
    }
}