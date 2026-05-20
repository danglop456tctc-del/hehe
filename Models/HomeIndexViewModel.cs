using System.Collections.Generic;

namespace DemoDatabase.Models
{
    public class HomeIndexViewModel
    {
        public List<CategorySummary> Categories { get; set; } = new();
        public List<Book> Books { get; set; } = new();
        public string SelectedCategory { get; set; } = "Tất cả";
    }

    public class CategorySummary
    {
        public string Category { get; set; } = null!;
        public int Count { get; set; }
    }
}
