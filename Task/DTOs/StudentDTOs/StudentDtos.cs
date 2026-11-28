namespace Task.DTOs.StudentDTOs
{

    public class StudentUpdateDto
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public int Age { get; set; }
        public int GroupId { get; set; }
    }
}
