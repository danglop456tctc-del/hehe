namespace DemoDatabase.Models
{
    public class Grade
    {
        public int GradeId { get; set; }
        public string GradeName { get; set; } = null!;
        public List<Student> Students { get; set; } = new List<Student>();
    }
}
