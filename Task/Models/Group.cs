namespace Task.Models
{
    public class Group : BaseEntity
    {
        public string Name { get; set; } = "";
        public DateTime StartDate { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;

        public List<Student> Students { get; set; } = new List<Student>();
    }
}
