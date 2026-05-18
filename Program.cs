using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.Services;

namespace LibraryManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // Инициализация базы данных
            using (var context = new LibraryContext())
            {
                Console.WriteLine("=== ИНИЦИАЛИЗАЦИЯ БАЗЫ ДАННЫХ ===");
                context.Database.EnsureCreated();
                Console.WriteLine("✓ База данных успешно создана/обновлена!\n");
            }
            
            // Запуск приложения
            RunApplication();
        }
        
        static void RunApplication()
        {
            using (var context = new LibraryContext())
            {
                var service = new LibraryService(context);
                
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║                   БИБЛИОТЕЧНАЯ СИСТЕМА                      ║");
                    Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
                    Console.WriteLine("║  1. Просмотр всех книг                                      ║");
                    Console.WriteLine("║  2. Просмотр всех читателей                                 ║");
                    Console.WriteLine("║  3. Просмотр выданных книг                                  ║");
                    Console.WriteLine("║  4. Добавить новую книгу                                    ║");
                    Console.WriteLine("║  5. Добавить нового читателя                                ║");
                    Console.WriteLine("║  6. Выдать книгу читателю                                   ║");
                    Console.WriteLine("║  7. Вернуть книгу                                           ║");
                    Console.WriteLine("║  8. Удалить книгу                                           ║");
                    Console.WriteLine("║  9. Статистика                                              ║");
                    Console.WriteLine("║  0. Выход                                                   ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
                    Console.Write("\nВыберите действие: ");
                    
                    var choice = Console.ReadLine();
                    
                    switch (choice)
                    {
                        case "1":
                            service.DisplayAllBooks();
                            break;
                            
                        case "2":
                            service.DisplayAllReaders();
                            break;
                            
                        case "3":
                            service.DisplayBorrowedBooks();
                            break;
                            
                        case "4":
                            AddNewBook(service);
                            break;
                            
                        case "5":
                            AddNewReader(service);
                            break;
                            
                        case "6":
                            BorrowBookMenu(service);
                            break;
                            
                        case "7":
                            ReturnBookMenu(service);
                            break;
                            
                        case "8":
                            DeleteBookMenu(service);
                            break;
                            
                        case "9":
                            service.ShowStatistics();
                            break;
                            
                        case "0":
                            Console.WriteLine("\nДо свидания!");
                            return;
                            
                        default:
                            Console.WriteLine("\n✗ Неверный выбор! Попробуйте снова.");
                            break;
                    }
                    
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }
        
        static void AddNewBook(LibraryService service)
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ НОВОЙ КНИГИ ===\n");
            
            var book = new Book();
            
            Console.Write("Введите название: ");
            string? title = Console.ReadLine();
            book.Title = title ?? string.Empty;
            
            Console.Write("Введите автора: ");
            string? author = Console.ReadLine();
            book.Author = author ?? string.Empty;
            
            Console.Write("Введите ISBN: ");
            string? isbn = Console.ReadLine();
            book.ISBN = isbn ?? string.Empty;
            
            Console.Write("Введите год издания: ");
            string? yearInput = Console.ReadLine();
            if (!string.IsNullOrEmpty(yearInput))
            {
                book.PublicationYear = int.Parse(yearInput);
            }
            
            Console.Write("Введите ID категории (1-5): ");
            string? categoryInput = Console.ReadLine();
            if (!string.IsNullOrEmpty(categoryInput))
            {
                book.CategoryId = int.Parse(categoryInput);
            }
            
            book.IsAvailable = true;
            
            service.AddBook(book);
        }
        
        static void AddNewReader(LibraryService service)
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ НОВОГО ЧИТАТЕЛЯ ===\n");
            
            var reader = new Reader();
            
            Console.Write("Введите ФИО: ");
            string? fullName = Console.ReadLine();
            reader.FullName = fullName ?? string.Empty;
            
            Console.Write("Введите Email: ");
            string? email = Console.ReadLine();
            reader.Email = email ?? string.Empty;
            
            Console.Write("Введите телефон: ");
            string? phone = Console.ReadLine();
            reader.Phone = phone ?? string.Empty;
            
            service.AddReader(reader);
        }
        
        static void BorrowBookMenu(LibraryService service)
        {
            Console.Clear();
            Console.WriteLine("=== ВЫДАЧА КНИГИ ===\n");
            
            service.DisplayAllBooks();
            Console.Write("\nВведите ID книги для выдачи: ");
            string? bookIdInput = Console.ReadLine();
            if (!string.IsNullOrEmpty(bookIdInput) && int.TryParse(bookIdInput, out int bookId))
            {
                service.DisplayAllReaders();
                Console.Write("\nВведите ID читателя: ");
                string? readerIdInput = Console.ReadLine();
                if (!string.IsNullOrEmpty(readerIdInput) && int.TryParse(readerIdInput, out int readerId))
                {
                    service.BorrowBook(bookId, readerId);
                }
                else
                {
                    Console.WriteLine("✗ Неверный ID читателя!");
                }
            }
            else
            {
                Console.WriteLine("✗ Неверный ID книги!");
            }
        }
        
        static void ReturnBookMenu(LibraryService service)
        {
            Console.Clear();
            Console.WriteLine("=== ВОЗВРАТ КНИГИ ===\n");
            
            service.DisplayBorrowedBooks();
            Console.Write("\nВведите ID книги для возврата: ");
            string? bookIdInput = Console.ReadLine();
            if (!string.IsNullOrEmpty(bookIdInput) && int.TryParse(bookIdInput, out int bookId))
            {
                service.ReturnBook(bookId);
            }
            else
            {
                Console.WriteLine("✗ Неверный ID книги!");
            }
        }
        
        static void DeleteBookMenu(LibraryService service)
        {
            Console.Clear();
            Console.WriteLine("=== УДАЛЕНИЕ КНИГИ ===\n");
            
            service.DisplayAllBooks();
            Console.Write("\nВведите ID книги для удаления: ");
            string? bookIdInput = Console.ReadLine();
            if (!string.IsNullOrEmpty(bookIdInput) && int.TryParse(bookIdInput, out int bookId))
            {
                Console.Write("Вы уверены? (y/n): ");
                string? confirmation = Console.ReadLine();
                if (confirmation?.ToLower() == "y")
                {
                    service.DeleteBook(bookId);
                }
                else
                {
                    Console.WriteLine("Операция отменена.");
                }
            }
            else
            {
                Console.WriteLine("✗ Неверный ID книги!");
            }
        }
    }
}