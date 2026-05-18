using Microsoft.EntityFrameworkCore;
using LibraryManagement.Models;

namespace LibraryManagement.Data
{
    public class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Простая строка подключения без JSON файлов
                optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=LibraryDB;Trusted_Connection=True;");
            }
        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Настройка связей
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<BorrowRecord>()
                .HasOne(br => br.Book)
                .WithMany(b => b.BorrowRecords)
                .HasForeignKey(br => br.BookId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<BorrowRecord>()
                .HasOne(br => br.Reader)
                .WithMany(r => r.BorrowRecords)
                .HasForeignKey(br => br.ReaderId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Уникальные индексы
            modelBuilder.Entity<Book>()
                .HasIndex(b => b.ISBN)
                .IsUnique()
                .HasFilter("[ISBN] IS NOT NULL");
            
            modelBuilder.Entity<Reader>()
                .HasIndex(r => r.Email)
                .IsUnique();
            
            // Seed Data - начальное заполнение
            SeedData(modelBuilder);
        }
        
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Категории
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Программирование", Description = "Книги по программированию и IT" },
                new Category { Id = 2, Name = "Художественная литература", Description = "Романы, повести, рассказы" },
                new Category { Id = 3, Name = "Наука", Description = "Научно-популярная литература" },
                new Category { Id = 4, Name = "История", Description = "Исторические книги" },
                new Category { Id = 5, Name = "Бизнес", Description = "Бизнес-литература и саморазвитие" }
            );
            
            // Книги
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "C# 9.0 и .NET 5", Author = "Марк Прайс", ISBN = "9785446116585", PublicationYear = 2021, CategoryId = 1, IsAvailable = true },
                new Book { Id = 2, Title = "Entity Framework Core в действии", Author = "Джон Смит", ISBN = "9785970609123", PublicationYear = 2020, CategoryId = 1, IsAvailable = true },
                new Book { Id = 3, Title = "Clean Code", Author = "Роберт Мартин", ISBN = "9780132350884", PublicationYear = 2008, CategoryId = 1, IsAvailable = true },
                new Book { Id = 4, Title = "Война и мир", Author = "Лев Толстой", ISBN = "9785171139275", PublicationYear = 1869, CategoryId = 2, IsAvailable = true },
                new Book { Id = 5, Title = "Преступление и наказание", Author = "Федор Достоевский", ISBN = "9785171181199", PublicationYear = 1866, CategoryId = 2, IsAvailable = true },
                new Book { Id = 6, Title = "Краткая история времени", Author = "Стивен Хокинг", ISBN = "9785367035013", PublicationYear = 1988, CategoryId = 3, IsAvailable = false },
                new Book { Id = 7, Title = "Sapiens", Author = "Юваль Ной Харари", ISBN = "9785916717768", PublicationYear = 2011, CategoryId = 4, IsAvailable = true },
                new Book { Id = 8, Title = "Atomic Habits", Author = "Джеймс Клир", ISBN = "9780735211292", PublicationYear = 2018, CategoryId = 5, IsAvailable = true }
            );
            
            // Читатели
            modelBuilder.Entity<Reader>().HasData(
                new Reader { Id = 1, FullName = "Иван Петров", Email = "ivan@example.com", Phone = "+79991234567", RegistrationDate = new DateTime(2023, 1, 15) },
                new Reader { Id = 2, FullName = "Мария Сидорова", Email = "maria@example.com", Phone = "+79997654321", RegistrationDate = new DateTime(2023, 2, 20) },
                new Reader { Id = 3, FullName = "Алексей Иванов", Email = "alex@example.com", Phone = "+79998887777", RegistrationDate = new DateTime(2023, 3, 10) },
                new Reader { Id = 4, FullName = "Елена Козлова", Email = "elena@example.com", Phone = "+79991112233", RegistrationDate = new DateTime(2023, 4, 5) }
            );
            
            // Записи о выдаче (некоторые книги уже выданы)
            modelBuilder.Entity<BorrowRecord>().HasData(
                new BorrowRecord { Id = 1, BookId = 6, ReaderId = 2, BorrowDate = new DateTime(2024, 1, 10), ReturnDate = null, Notes = "Книга о космологии" }
            );
        }
    }
}