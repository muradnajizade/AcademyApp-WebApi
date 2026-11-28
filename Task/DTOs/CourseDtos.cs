namespace Task.DTOs
{
    public class CourseCreateDto
    {
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
    }

    public class CourseGetDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int GroupCount { get; set; }
    }

    public class CourseUpdateDto
    {
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
    }
}
