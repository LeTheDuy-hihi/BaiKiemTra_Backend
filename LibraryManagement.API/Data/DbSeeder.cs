using LibraryManagement.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Đảm bảo roles đã tồn tại
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }
            if (!await roleManager.RoleExistsAsync("Librarian"))
            {
                await roleManager.CreateAsync(new IdentityRole("Librarian"));
            }
            if (!await roleManager.RoleExistsAsync("Reader"))
            {
                await roleManager.CreateAsync(new IdentityRole("Reader"));
            }

            // Seed Categories nếu chưa có
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Công nghệ thông tin", Description = "Sách về lập trình, AI, Database" },
                    new Category { Name = "Kinh tế", Description = "Sách về kinh tế, quản trị" },
                    new Category { Name = "Văn học", Description = "Tiểu thuyết, thơ ca" }
                };

                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }

            // Tạo Admin user nếu chưa có
            var adminUser = await userManager.FindByNameAsync("admin");
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = "admin",
                    Email = "admin@library.com",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Admin123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Tạo Librarian user nếu chưa có
            var librarianUser = await userManager.FindByNameAsync("librarian1");
            if (librarianUser == null)
            {
                librarianUser = new IdentityUser
                {
                    UserName = "librarian1",
                    Email = "librarian@library.com",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(librarianUser, "Lib123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(librarianUser, "Librarian");
                }
            }

            // Tạo Reader user nếu chưa có
            var readerUser = await userManager.FindByNameAsync("reader1");
            if (readerUser == null)
            {
                readerUser = new IdentityUser
                {
                    UserName = "reader1",
                    Email = "reader@library.com",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(readerUser, "Reader123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(readerUser, "Reader");
                }
            }

            // Seed Books nếu chưa có
            if (!await context.Books.AnyAsync())
            {
                var categories = await context.Categories.ToListAsync();
                if (categories.Any())
                {
                    var books = new List<Book>
                    {
                        new Book
                        {
                            Title = "Lập trình C# nâng cao",
                            Author = "Nguyễn Văn A",
                            ISBN = "978-1234567890",
                            PublishedYear = 2024,
                            Price = 250000,
                            CategoryId = categories[0].Id,
                            IsPublic = true,
                            CreatedAt = DateTime.Now
                        },
                        new Book
                        {
                            Title = "Kinh tế học đại cương",
                            Author = "Trần Thị B",
                            ISBN = "978-1234567891",
                            PublishedYear = 2023,
                            Price = 180000,
                            CategoryId = categories[1].Id,
                            IsPublic = true,
                            CreatedAt = DateTime.Now
                        },
                        new Book
                        {
                            Title = "Tiểu thuyết hay",
                            Author = "Lê Văn C",
                            ISBN = "978-1234567892",
                            PublishedYear = 2022,
                            Price = 150000,
                            CategoryId = categories[2].Id,
                            IsPublic = false,
                            CreatedAt = DateTime.Now
                        }
                    };

                    context.Books.AddRange(books);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}

