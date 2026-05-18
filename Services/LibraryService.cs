using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Services
{
    public class LibraryService
    {
        private readonly LibraryContext _context;
        
        public LibraryService(LibraryContext context)
        {
            _context = context;
        }
        
        // CREATE
        public void AddBook(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
            Console.WriteLine("✓ Книга успешно добавлена!");
        }
        
        public void AddReader(Reader reader)
        {
            _context.Readers.Add(reader);
            _context.SaveChanges();
            Console.WriteLine("✓ Читатель успешно добавлен!");
        }
        
        // READ
        public void DisplayAllBooks()
        {
            var books = _context.Books
                .Include(b => b.Category)
                .OrderBy(b => b.Id)
                .ToList();
            
            if (!books.Any())
            {
                Console.WriteLine("\nНет книг в библиотеке.");
                return;
            }
            
            Console.WriteLine("\n" + new string('-', 100));
            Console.WriteLine($"{"ID",-5} {"Название",-40} {"Автор",-25} {"Категория",-20} {"Доступна",-8}");
            Console.WriteLine(new string('-', 100));
            
            foreach (var book in books)
            {
                string title = book.Title.Length > 38 ? book.Title.Substring(0, 35) + "..." : book.Title;
                string author = book.Author.Length > 23 ? book.Author.Substring(0, 20) + "..." : book.Author;
                string category = book.Category?.Name ?? "Нет категории";
                
                Console.WriteLine($"{book.Id,-5} {title,-40} {author,-25} {category,-20} {(book.IsAvailable ? "Да" : "Нет"),-8}");
            }
            
            Console.WriteLine(new string('-', 100));
        }
        
        public void DisplayAllReaders()
        {
            var readers = _context.Readers.OrderBy(r => r.Id).ToList();
            
            if (!readers.Any())
            {
                Console.WriteLine("\nНет зарегистрированных читателей.");
                return;
            }
            
            Console.WriteLine("\n" + new string('-', 85));
            Console.WriteLine($"{"ID",-5} {"ФИО",-30} {"Email",-30} {"Телефон",-15}");
            Console.WriteLine(new string('-', 85));
            
            foreach (var reader in readers)
            {
                string name = reader.FullName.Length > 28 ? reader.FullName.Substring(0, 25) + "..." : reader.FullName;
                string email = reader.Email.Length > 28 ? reader.Email.Substring(0, 25) + "..." : reader.Email;
                
                Console.WriteLine($"{reader.Id,-5} {name,-30} {email,-30} {reader.Phone,-15}");
            }
            
            Console.WriteLine(new string('-', 85));
        }
        
        public void DisplayBorrowedBooks()
        {
            var borrowRecords = _context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.Reader)
                .Where(br => br.ReturnDate == null)
                .ToList();
            
            if (!borrowRecords.Any())
            {
                Console.WriteLine("\nНет выданных книг.");
                return;
            }
            
            Console.WriteLine("\n" + new string('-', 105));
            Console.WriteLine($"{"ID",-5} {"Книга",-45} {"Читатель",-30} {"Дата выдачи",-15}");
            Console.WriteLine(new string('-', 105));
            
            foreach (var record in borrowRecords)
            {
                string book = record.Book?.Title ?? "Неизвестно";
                if (book.Length > 43) book = book.Substring(0, 40) + "...";
                string reader = record.Reader?.FullName ?? "Неизвестно";
                if (reader.Length > 28) reader = reader.Substring(0, 25) + "...";
                string date = record.BorrowDate.ToString("dd.MM.yyyy");
                
                Console.WriteLine($"{record.Id,-5} {book,-45} {reader,-30} {date,-15}");
            }
            
            Console.WriteLine(new string('-', 105));
        }
        
        // UPDATE
        public void UpdateBook(int id, string newTitle, string newAuthor)
        {
            var book = _context.Books.Find(id);
            if (book != null)
            {
                book.Title = newTitle;
                book.Author = newAuthor;
                _context.SaveChanges();
                Console.WriteLine("✓ Книга успешно обновлена!");
            }
            else
            {
                Console.WriteLine("✗ Книга не найдена!");
            }
        }
        
        // DELETE
        public void DeleteBook(int id)
        {
            var book = _context.Books.Find(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
                Console.WriteLine("✓ Книга успешно удалена!");
            }
            else
            {
                Console.WriteLine("✗ Книга не найдена!");
            }
        }
        
        public void DeleteReader(int id)
        {
            var reader = _context.Readers.Find(id);
            if (reader != null)
            {
                _context.Readers.Remove(reader);
                _context.SaveChanges();
                Console.WriteLine("✓ Читатель успешно удален!");
            }
            else
            {
                Console.WriteLine("✗ Читатель не найден!");
            }
        }
        
        // BUSINESS OPERATIONS
        public void BorrowBook(int bookId, int readerId)
        {
            var book = _context.Books.Find(bookId);
            var reader = _context.Readers.Find(readerId);
            
            if (book == null)
            {
                Console.WriteLine("✗ Книга не найдена!");
                return;
            }
            
            if (reader == null)
            {
                Console.WriteLine("✗ Читатель не найден!");
                return;
            }
            
            if (!book.IsAvailable)
            {
                Console.WriteLine("✗ Книга уже выдана другому читателю!");
                return;
            }
            
            var borrowRecord = new BorrowRecord
            {
                BookId = bookId,
                ReaderId = readerId,
                BorrowDate = DateTime.Now,
                Notes = $"Выдана {DateTime.Now:d}"
            };
            
            book.IsAvailable = false;
            _context.BorrowRecords.Add(borrowRecord);
            _context.SaveChanges();
            
            Console.WriteLine($"✓ Книга '{book.Title}' выдана читателю {reader.FullName}");
        }
        
        public void ReturnBook(int bookId)
        {
            var book = _context.Books.Find(bookId);
            if (book == null)
            {
                Console.WriteLine("✗ Книга не найдена!");
                return;
            }
            
            var borrowRecord = _context.BorrowRecords
                .FirstOrDefault(br => br.BookId == bookId && br.ReturnDate == null);
            
            if (borrowRecord == null)
            {
                Console.WriteLine("✗ Эта книга не числится выданной!");
                return;
            }
            
            borrowRecord.ReturnDate = DateTime.Now;
            borrowRecord.Notes += $", Возвращена {DateTime.Now:d}";
            book.IsAvailable = true;
            _context.SaveChanges();
            
            Console.WriteLine($"✓ Книга '{book.Title}' возвращена в библиотеку!");
        }
        
        public void ShowStatistics()
        {
            var totalBooks = _context.Books.Count();
            var availableBooks = _context.Books.Count(b => b.IsAvailable);
            var totalReaders = _context.Readers.Count();
            var borrowedBooks = _context.BorrowRecords.Count(br => br.ReturnDate == null);
            
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("         СТАТИСТИКА БИБЛИОТЕКИ");
            Console.WriteLine(new string('=', 50));
            Console.WriteLine($"Всего книг: {totalBooks}");
            Console.WriteLine($"Доступно книг: {availableBooks}");
            Console.WriteLine($"Выдано книг: {borrowedBooks}");
            Console.WriteLine($"Всего читателей: {totalReaders}");
            Console.WriteLine(new string('=', 50));
        }
    }
}