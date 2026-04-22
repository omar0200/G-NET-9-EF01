namespace G_NET_9_EF01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new AppDbContext())
            {
                var category = new Category
                {
                    Name = "Programming",
                    Description = "Coding Books",
                    IsActive = true
                };

                var author = new Author
                {
                    FirstName = "omar",
                    LastName = "Ahmed",
                    Email = "omar@gmail.com",
                    Bio = "Developer",
                    DateOfBirth = new DateTime(2000, 1, 1)
                };

                var book = new Book
                {
                    Title = "EF Core Guide",
                    ISBN = "123456",
                    Price = 200,
                    Pages = 300,
                    PublishedYear = 2024,
                    InStock = true,
                    Category = category, 
                    Authors = new List<Author> { author }
                };

                context.Books.Add(book);
                context.SaveChanges();
            }
        }
    }
}
