namespace Task.DTOs.GroupDTOs
{

    public class GroupUpdateDto
    {
        public string Name { get; set; } = "";
        public DateTime StartDate { get; set; }
        public int CourseId { get; set; }
        public int TeacherId { get; set; }
    }
}
