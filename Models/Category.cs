namespace DemoDatabase.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public List<Book> Books { get; set; } = new();
    }
}