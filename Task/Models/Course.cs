namespace Task.Models
{
    public class Course : BaseEntity
    {
        public string Name { get; set; } = "";
        public decimal Price { get; set; }

        public List<Group> Groups { get; set; } = new List<Group>();
    }
}
