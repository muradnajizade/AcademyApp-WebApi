namespace Task.DTOs
{
    public class GroupCreateDto
    {
        public string Name { get; set; } = "";
        public DateTime StartDate { get; set; }
        public int CourseId { get; set; }
        public int TeacherId { get; set; }
    }

    public class GroupGetDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public DateTime StartDate { get; set; }
        public string CourseName { get; set; } = "";
        public string TeacherName { get; set; } = "";
        public int StudentCount { get; set; }
    }

    public class GroupUpdateDto
    {
        public string Name { get; set; } = "";
        public DateTime StartDate { get; set; }
        public int CourseId { get; set; }
        public int TeacherId { get; set; }
    }
}
