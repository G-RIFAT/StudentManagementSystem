namespace StudentManagementSystem.Models
{
    public class StudentsIndexVM
    {
        public List<Student> Students { get; set; } = new List<Student>();
        public int TotalCount { get; set; }
        public int AdultsCount { get; set; }
        public string? Search { get; set; }
        public bool AdultsOnly { get; set; }
    }
}
