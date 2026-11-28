namespace Task.DTOs.CourseDTOs
{
    public class CourseGetDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int GroupCount { get; set; }
        public List<string> TeacherNames { get; set; } = new List<string>();
    }
}
