namespace Task.DTOs.GroupDTOs
{
    public class GroupCreateDto
    {
        public string Name { get; set; } = "";
        public DateTime StartDate { get; set; }
        public int CourseId { get; set; }
        public int TeacherId { get; set; }
    }
}
