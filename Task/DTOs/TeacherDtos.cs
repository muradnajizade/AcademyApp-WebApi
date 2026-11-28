namespace Task.DTOs
{
    public class TeacherCreateDto
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public decimal Salary { get; set; }
    }

    public class TeacherGetDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public decimal Salary { get; set; }
        public int GroupCount { get; set; }
    }

    public class TeacherUpdateDto
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public decimal Salary { get; set; }
    }
}
