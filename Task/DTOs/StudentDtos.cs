namespace Task.DTOs
{
    public class StudentCreateDto
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public int Age { get; set; }
        public int GroupId { get; set; }
    }

    public class StudentGetDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public int Age { get; set; }
        public string GroupName { get; set; } = "";
    }

    public class StudentUpdateDto
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public int Age { get; set; }
        public int GroupId { get; set; }
    }
}
