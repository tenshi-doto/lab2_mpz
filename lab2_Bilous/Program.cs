using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LibrarySystem
{
    // --- Моделі даних (Entities) ---

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Book> Books { get; set; } = new List<Book>();
    }

    public class Author
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Country { get; set; }
        public List<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    }

    public class Book
    {
        public int Id { get; set; }
        public string Isbn { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        
        // Зовнішній ключ та навігаційна властивість до категорії
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public List<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
        public List<Loan> Loans { get; set; } = new List<Loan>();

        // Метод для отримання імені першого автора (для зручності виводу)
        public string GetPrimaryAuthorName()
        {
            var primary = BookAuthors.OrderBy(ba => ba.AuthorOrder).FirstOrDefault();
            return primary?.Author?.FullName ?? "Автор не вказан";
        }
    }

    // Проміжна сутність для зв'язку M:N
    public class BookAuthor
    {
        public int BookId { get; set; }
        public Book Book { get; set; }
        
        public int AuthorId { get; set; }
        public Author Author { get; set; }
        
        public int AuthorOrder { get; set; } // Порядок авторів у книзі
    }

    public class Reader
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Contacts { get; set; }
        
        public List<Loan> Loans { get; set; } = new List<Loan>();
        
        // Для швидкого доступу до останнього активного замовлення (як у вашому коді)
        public Loan ActiveLoan { get; set; }
        public int? ActiveLoanId { get; set; }
    }

    public class Librarian
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public List<Loan> ProcessedLoans { get; set; } = new List<Loan>();

        // Метод взаємодії: Бібліотекар створює замовлення
        public Loan IssueLoan(int loanId, Book book, Reader reader, int days)
        {
            var loan = new Loan
            {
                Id = loanId,
                IssuedAt = DateTime.Today,
                DueAt = DateTime.Today.AddDays(days),
                Book = book,
                BookId = book.Id,
                Reader = reader,
                ReaderId = reader.Id,
                Librarian = this,
                LibrarianId = this.Id
            };

            // Оновлюємо зв'язки
            reader.Loans.Add(loan);
            reader.ActiveLoan = loan;
            reader.ActiveLoanId = loan.Id;
            
            this.ProcessedLoans.Add(loan);
            book.Loans.Add(loan);

            return loan;
        }
    }

    public class Loan
    {
        public int Id { get; set; }
        public DateTime IssuedAt { get; set; }
        public DateTime DueAt { get; set; }

        public int ReaderId { get; set; }
        public Reader Reader { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; }

        public int LibrarianId { get; set; }
        public Librarian Librarian { get; set; }
    }

    // --- Основна програма ---

    class Program
    {
        static void Main(string[] args)
        {
            // Налаштування кодування для коректного виводу кирилиці
            Console.OutputEncoding = Encoding.UTF8;

            // 1. Створення довідкових даних (Категорія та Автор)
            var sci = new Category { Id = 1, Name = "Наукова література" };
            var author = new Author { Id = 1, FullName = "Іван Франко", Country = "Україна" };

            // 2. Створення книги
            var book = new Book
            {
                Id = 1,
                Isbn = "978-966-00-0000-0",
                Title = "Збірка праць",
                Year = 2020,
                Category = sci,
                CategoryId = sci.Id
            };

            // 3. Налаштування зв'язку Автор-Книга
            // Додаємо автора до книги з порядковим номером 1
            var link = new BookAuthor 
            { 
                Book = book, 
                BookId = book.Id, 
                Author = author, 
                AuthorId = author.Id, 
                AuthorOrder = 1 
            };
            
            book.BookAuthors.Add(link);
            author.BookAuthors.Add(link);

            // 4. Створення учасників процесу
            var librarian = new Librarian { Id = 1, FullName = "Олена Бібліотекар" };
            var reader = new Reader { Id = 1, FullName = "Петренко Олег", Contacts = "olex@example.com" };

            // 5. Процес видачі книги (використовуємо метод бібліотекаря)
            // Замість ручного створення об'єкта Loan, делегуємо це методу IssueLoan
            var loan = librarian.IssueLoan(100, book, reader, 14);

            // 6. Виведення інформації (як на скріншоті)
            Console.WriteLine($"Замовлення #{loan.Id} створено:");
            
            // Формування рядка виводу
            string output = $"Книга '{book.Title}' " +
                            $"автора '{book.GetPrimaryAuthorName()}' " +
                            $"з категорії '{book.Category.Name}' " +
                            $"видана читачу {reader.FullName} " +
                            $"бібліотекарем {librarian.FullName}.";

            Console.WriteLine(output);

            // Для затримки консолі
            Console.ReadKey();
        }
    }
}

