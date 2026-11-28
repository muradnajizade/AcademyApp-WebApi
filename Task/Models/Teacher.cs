namespace Task.Models
{
    public class Teacher : BaseEntity
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public decimal Salary { get; set; }

        public List<Group> Groups { get; set; } = new List<Group>();
    }
}
