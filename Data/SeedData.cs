using Microsoft.EntityFrameworkCore;
using DemoDatabase.Models;

namespace DemoDatabase.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Database.Migrate();

            var gradeNames = new[]
            {
                "Cuộc sống",
                "Lập trình",
                "Sức khỏe",
                "Văn học",
                "Khoa học",
                "Tin học",
                "Toán",
                "Ngoại ngữ",
                "Lịch sử",
                "Địa lý"
            };

            var existingGradeNames = context.Grades.Select(g => g.GradeName).ToHashSet();
            var newGrades = gradeNames
                .Where(name => !existingGradeNames.Contains(name))
                .Select(name => new Grade { GradeName = name })
                .ToList();

            if (newGrades.Any())
            {
                context.Grades.AddRange(newGrades);
                context.SaveChanges();
            }

            var categoryNames = new[] { "Cuộc sống", "Lập trình", "Sức khỏe" };
            var existingCategoryNames = context.Categories.Select(c => c.CategoryName).ToHashSet();
            var newCategories = categoryNames
                .Where(name => !existingCategoryNames.Contains(name))
                .Select(name => new Category { CategoryName = name })
                .ToList();

            if (newCategories.Any())
            {
                context.Categories.AddRange(newCategories);
                context.SaveChanges();
            }

            if (!context.Books.Any())
            {
                var cauocSong = context.Categories.First(c => c.CategoryName == "Cuộc sống");
                var lapTrinh = context.Categories.First(c => c.CategoryName == "Lập trình");
                var sucKhoe = context.Categories.First(c => c.CategoryName == "Sức khỏe");

                context.Books.AddRange(
                    new Book
                    {
                        Title = "Cho Tôi Xin Một Vé Đi Tuổi Thơ",
                        Author = "Nguyễn Nhật Ánh",
                        CategoryId = cauocSong.CategoryId,
                        Description = "Tác giả dẫn người đọc trở về tuổi thơ 10-20 với những kỷ niệm thân thương và cảm xúc rất đời.",
                        Price = 61600,
                        ImageUrl = "https://i.imgur.com/2cnM8xU.png"
                    },
                    new Book
                    {
                        Title = "Cuộc Sống Rất Giống Cuộc Đời",
                        Author = "Hải Đỗ",
                        CategoryId = cauocSong.CategoryId,
                        Description = "Một cuốn sách truyền cảm hứng về hành trình trở thành phiên bản tốt hơn của chính mình.",
                        Price = 61000,
                        ImageUrl = "https://i.imgur.com/WQHkWmP.png"
                    },
                    new Book
                    {
                        Title = "Lập Trình Web Cơ Bản",
                        Author = "Nguyễn Văn A",
                        CategoryId = lapTrinh.CategoryId,
                        Description = "Hướng dẫn xây dựng website bằng ASP.NET Core và C# cho người mới bắt đầu.",
                        Price = 72000,
                        ImageUrl = "https://i.imgur.com/zq2D3vC.png"
                    },
                    new Book
                    {
                        Title = "Sức Khỏe Và Cuộc Sống",
                        Author = "Trần Thị B",
                        CategoryId = sucKhoe.CategoryId,
                        Description = "Bí quyết giữ gìn sức khỏe hàng ngày cho cuộc sống năng động.",
                        Price = 58000,
                        ImageUrl = "https://i.imgur.com/n2EvB1X.png"
                    }
                );

                context.SaveChanges();
            }

            if (!context.Students.Any())
            {
                var gradeCuocSong = context.Grades.First(g => g.GradeName == "Cuộc sống");
                var gradeLapTrinh = context.Grades.First(g => g.GradeName == "Lập trình");
                var gradeSucKhoe = context.Grades.First(g => g.GradeName == "Sức khỏe");

                context.Students.AddRange(
                    new Student { FirstName = "Nguyễn", LastName = "Văn A", GradeId = gradeCuocSong.GradeId },
                    new Student { FirstName = "Trần", LastName = "Thị B", GradeId = gradeLapTrinh.GradeId },
                    new Student { FirstName = "Lê", LastName = "Minh C", GradeId = gradeCuocSong.GradeId },
                    new Student { FirstName = "Hoàng", LastName = "Dương", GradeId = gradeSucKhoe.GradeId }
                );

                context.SaveChanges();
            }
        }
    }
}
