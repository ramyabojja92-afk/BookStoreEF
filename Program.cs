using BookStoreEF.Models;
using System;
using System.Linq;

namespace BookStoreEF
{
    public class Program
    {
        
        static BookStoreContext context = new BookStoreContext();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== BookStore Application ===");
                
                Console.WriteLine(" 1. List all books");
                Console.WriteLine(" 2. List all stores");
                Console.WriteLine(" 3. List stock for a store");
                Console.WriteLine(" 4. Add book to a store");
                Console.WriteLine(" 5. Remove book from a store");
              
                Console.WriteLine(" 6. List authors");
                Console.WriteLine(" 7. Add new author");
                Console.WriteLine(" 8. Edit author");
                Console.WriteLine(" 9. Delete author");
                Console.WriteLine("10. Add new book (title)");
                Console.WriteLine("11. Edit book");
                Console.WriteLine("12. Delete book");
                
                Console.WriteLine(" 0. Exit");
                Console.Write("\nChoose option: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowAllBooks(); break;
                    case "2": ShowAllStores(); break;
                    case "3": ShowStoreStock(); break;
                    case "4": AddBookToStore(); break;
                    case "5": RemoveBookFromStore(); break;
                    case "6": ShowAllAuthors(); break;
                    case "7": AddNewAuthor(); break;
                    case "8": EditAuthor(); break;
                    case "9": DeleteAuthor(); break;
                    case "10": AddNewBook(); break;
                    case "11": EditBook(); break;
                    case "12": DeleteBook(); break;
                    case "0":
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Press ENTER...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        

        static void ShowAllBooks()
        {
            Console.WriteLine("=== All Books ===\n");

            var books = context.Books.ToList();

            if (!books.Any())
            {
                Console.WriteLine("No books in catalog.");
            }
            else
            {
                foreach (var book in books)
                {
                    Console.WriteLine($"{book.Title} ({book.Isbn13})");
                }
            }

            Console.WriteLine("\nPress ENTER to continue...");
            Console.ReadLine();
        }

            
        

        static void ShowAllStores()
        {
            Console.WriteLine("=== All Stores ===\n");

            var stores = context.Stores.ToList();

            if (!stores.Any())
            {
                Console.WriteLine("No stores found.");
            }
            else
            {
                foreach (var store in stores)
                {
                    Console.WriteLine($"{store.StoreId}: {store.StoreName}");
                }
            }

            Console.WriteLine("\nPress ENTER to continue...");
            Console.ReadLine();
        }

        static void ShowStoreStock()
        {
            Console.Clear();
            Console.WriteLine("=== Store Stock ===\n");

            // List all stores first
            var stores = context.Stores
                .OrderBy(s => s.StoreId)
                .ToList();

            if (!stores.Any())
            {
                Console.WriteLine("There are no stores in the database.");
                Console.WriteLine("Press any key to return to menu...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Available stores:");
            foreach (var s in stores)
            {
                Console.WriteLine($"{s.StoreId}: {s.StoreName}");
            }

            Console.WriteLine();

            // Ask user to choose store id
            Console.Write("Enter store id: ");
            var storeIdText = Console.ReadLine();
            if (!int.TryParse(storeIdText, out int storeId))
            {
                Console.WriteLine("Invalid store id.");
                Console.ReadKey();
                return;
            }

            var store = context.Stores.FirstOrDefault(s => s.StoreId == storeId);
            if (store == null)
            {
                Console.WriteLine("Store not found.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nStock for store: {store.StoreName}\n");

            bool anyFound = false;

            var storeStock = context.StockBalances
                .Where(sb => sb.StoreId == storeId)
                .ToList();

            foreach (var stockbalance in storeStock)
            {
                anyFound = true;

                var book = context.Books.FirstOrDefault(b => b.Isbn13 == stockbalance.Isbn13);
                var title = book.Title;
                int qty = stockbalance.Quantity?? 0;

                Console.WriteLine($"Book: {title} (ISBN: {stockbalance.Isbn13})  Quantity: {qty}");
            }

            if (!anyFound)
            {
                Console.WriteLine("No stock in this store.");
            }

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }
        static void AddBookToStore()
        {
            Console.Clear();
            Console.WriteLine("=== Add Book to Store ===\n");

            //  List all stores
            var stores = context.Stores
                .OrderBy(s => s.StoreId)
                .ToList();

            if (!stores.Any())
            {
                Console.WriteLine("There are no stores in the database.");
                Console.WriteLine("Press any key to return...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Available stores:");
            foreach (var s in stores)
            {
                Console.WriteLine($"{s.StoreId}: {s.StoreName}");
            }

            Console.Write("\nEnter store id: ");
            if (!int.TryParse(Console.ReadLine(), out int storeId))
            {
                Console.WriteLine("Invalid store id.");
                Console.ReadKey();
                return;
            }

            var store = context.Stores.FirstOrDefault(s => s.StoreId == storeId);
            if (store == null)
            {
                Console.WriteLine("Store not found.");
                Console.ReadKey();
                return;
            }

            // List all books
            Console.Clear();
            Console.WriteLine("=== Add Book to Store ===\n");
            Console.WriteLine($"Selected store: {store.StoreName}\n");

            var books = context.Books
                .OrderBy(b => b.Title)
                .ToList();

            if (!books.Any())
            {
                Console.WriteLine("There are no books in the database.");
                Console.WriteLine("Press any key to return...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Available books:");
            foreach (var b in books)
            {
                Console.WriteLine($"{b.Isbn13}: {b.Title}");
            }

            Console.Write("\nEnter ISBN13 of the book to add: ");
            var isbn = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(isbn))
            {
                Console.WriteLine("ISBN cannot be empty.");
                Console.ReadKey();
                return;
            }

            var book = context.Books.FirstOrDefault(b => b.Isbn13 == isbn);
            if (book == null)
            {
                Console.WriteLine("Book not found.");
                Console.ReadKey();
                return;
            }

            // Ask for quantity
            Console.Write("Enter quantity to add: ");
            if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
            {
                Console.WriteLine("Invalid quantity (must be > 0).");
                Console.ReadKey();
                return;
            }

            //  Update
            var stock = context.StockBalances
                .FirstOrDefault(sb => sb.StoreId == storeId && sb.Isbn13 == isbn);

            if (stock == null)
            {
                
                stock = new StockBalance
                {
                    StoreId = storeId,
                    Isbn13 = isbn,
                    Quantity = qty
                };
                context.StockBalances.Add(stock);
            }
            else
            {
                
                int currentQty = stock.Quantity ?? 0;
                stock.Quantity = currentQty + qty;
            }

            context.SaveChanges();

            Console.WriteLine($"\nAdded {qty} copies of \"{book.Title}\" to store {store.StoreName}.");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
        }



        static void RemoveBookFromStore()
        {
            Console.Clear();
            Console.WriteLine("=== Remove Book from Store ===\n");

            var stores = context.Stores.OrderBy(s => s.StoreId).ToList();
            foreach (var s in stores)
            {
                Console.WriteLine($"{s.StoreId}: {s.StoreName}");
            }

            Console.Write("\nEnter store id: ");
            if (!int.TryParse(Console.ReadLine(), out int storeId))
            {
                Console.WriteLine("Invalid store id.");
                
                return;
            }

            var store = context.Stores.FirstOrDefault(s => s.StoreId == storeId);
            if (store == null)
            {
                Console.WriteLine("Store not found.");
                
                return;
            }

            var stockRows = context.StockBalances
                .Where(sb => sb.StoreId == storeId)
                .ToList();

            if (!stockRows.Any())
            {
                Console.WriteLine("This store has no stock.");
                
                return;
            }

            Console.WriteLine($"\nCurrent stock in {store.StoreName}:");
            foreach (var sb in stockRows)
            {
                var book = context.Books.FirstOrDefault(b => b.Isbn13 == sb.Isbn13);
                var title = book.Title;
                int qty = sb.Quantity ?? 0;
                Console.WriteLine($"{sb.Isbn13}: {title} - Quantity: {qty}");
            }

            Console.Write("\nEnter ISBN of the book to remove: ");
            string isbn = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(isbn))
            {
                Console.WriteLine("ISBN cannot be empty.");
               
                return;
            }

            var stockRow = stockRows.FirstOrDefault(sb => sb.Isbn13 == isbn);
            if (stockRow == null)
            {
                Console.WriteLine("Book not found in this store's stock.");
                
                return;
            }

            Console.Write("Enter quantity to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int qtyToRemove) || qtyToRemove <= 0)
            {
                Console.WriteLine("Invalid quantity.");
                
                return;
            }

            int currentQty = stockRow.Quantity ?? 0;
            int newQty = currentQty - qtyToRemove;

            if (newQty > 0)
            {
                stockRow.Quantity = newQty;
                Console.WriteLine($"New quantity: {newQty}");
            }
            else
            {
                context.StockBalances.Remove(stockRow);
                Console.WriteLine("Quantity is zero or less. Stock row removed.");
            }

            context.SaveChanges();
            
        }


        static void ShowAllAuthors()
        {
            Console.Clear();
            Console.WriteLine("=== Authors ===\n");

            var authors = context.Authors
                .OrderBy(a => a.AuthorId)
                .ToList();

            if (!authors.Any())
            {
                Console.WriteLine("No authors in the database.");
            }
            else
            {
                foreach (var a in authors)
                {
                    
                    string fullName = $"{a.FirstName} {a.LastName}";
                    Console.WriteLine($"{a.AuthorId}: {fullName}");
                }
            }

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }


            
        

        static void AddNewAuthor()
        {
            Console.Clear();
            Console.WriteLine("=== Add New Author ===\n");

            Console.Write("First name: ");
            string firstName = Console.ReadLine();

            Console.Write("Last name: ");
            string lastName = Console.ReadLine();

            Console.Write("Date of birth (yyyy-MM-dd, optional): ");
            string dobText = Console.ReadLine();
            DateOnly? dob = null;
            if (!string.IsNullOrWhiteSpace(dobText))
            {
                if (DateOnly.TryParse(dobText, out var parsed))
                    dob = parsed;
                else
                    Console.WriteLine("Invalid date, will be ignored.");
            }

            var newAuthor = new Author
            {
                FirstName = firstName,
                LastName = lastName,
                DateOfBirth = dob
            };

            context.Authors.Add(newAuthor);
            context.SaveChanges();

            Console.WriteLine($"Author added with ID: {newAuthor.AuthorId}");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
        }
            
        

        static void EditAuthor()
        {
            Console.Clear();
            Console.WriteLine("=== Edit Author ===\n");

            var authors = context.Authors.OrderBy(a => a.AuthorId).ToList();
            foreach (var a in authors)
            {
                Console.WriteLine($"{a.AuthorId}: {a.FirstName} {a.LastName} ({a.DateOfBirth})");
            }

            Console.Write("\nEnter author id to edit: ");
            if (!int.TryParse(Console.ReadLine(), out int authorId))
            {
                Console.WriteLine("Invalid author id.");
                
                return;
            }

            var author = context.Authors.FirstOrDefault(a => a.AuthorId == authorId);
            if (author == null)
            {
                Console.WriteLine("Author not found.");
                
                return;
            }

            Console.Write($"First name ({author.FirstName}): ");
            string? newFirst = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newFirst))
                author.FirstName = newFirst;

            Console.Write($"Last name ({author.LastName}): ");
            string? newLast = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newLast))
                author.LastName = newLast;

            Console.Write($"Date of birth ({author.DateOfBirth} - yyyy-MM-dd, optional): ");
            string? dobText = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(dobText))
            {
                if (DateOnly.TryParse(dobText, out var newDob))
                    author.DateOfBirth = newDob;
                else
                    Console.WriteLine("Invalid date. Keeping old value.");
            }

            context.SaveChanges();
            Console.WriteLine("Author updated.");
            
        }

        static void DeleteAuthor()
        {
            Console.Clear();
            Console.WriteLine("=== Delete Author ===\n");

            var authors = context.Authors.OrderBy(a => a.AuthorId).ToList();
            foreach (var a in authors)
            {
                Console.WriteLine($"{a.AuthorId}: {a.FirstName} {a.LastName}");
            }

            Console.Write("\nEnter author id to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int authorId))
            {
                Console.WriteLine("Invalid author id.");
                
                return;
            }

            var authorToDelete = context.Authors.FirstOrDefault(a => a.AuthorId == authorId);
            if (authorToDelete == null)
            {
                Console.WriteLine("Author not found.");
                
                return;
            }

            bool hasBooks = context.Books.Any(b => b.AuthorId == authorId);
            if (hasBooks)
            {
                Console.WriteLine("Cannot delete this author because they still have books.");
                Console.WriteLine("Delete or reassign their books first.");
                
                return;
            }

            Console.Write($"Are you sure you want to delete {authorToDelete.FirstName} {authorToDelete.LastName}? (y/n): ");
            var confirm = Console.ReadLine();
            if (confirm?.ToLower() != "y")
            {
                Console.WriteLine("Delete cancelled.");
                
                return;
            }

            context.Authors.Remove(authorToDelete);
            context.SaveChanges();
            Console.WriteLine("Author deleted.");
           
        }

        

        static void AddNewBook()
        {
            Console.Clear();
            Console.WriteLine("=== Add New Book (Title) ===\n");

            
            var authors = context.Authors.OrderBy(a => a.AuthorId).ToList();
            foreach (var a in authors)
            {
                Console.WriteLine($"{a.AuthorId}: {a.FirstName} {a.LastName}");
            }

            Console.Write("\nEnter author id: ");
            if (!int.TryParse(Console.ReadLine(), out int authorId))
            {
                Console.WriteLine("Invalid author id.");
               
                return;
            }

            var author = context.Authors.FirstOrDefault(a => a.AuthorId == authorId);
            if (author == null)
            {
                Console.WriteLine("Author not found.");
                
                return;
            }

            Console.Write("ISBN13: ");
            string? isbn = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(isbn))
            {
                Console.WriteLine("ISBN cannot be empty.");
               
                return;
            }

            if (context.Books.Any(b => b.Isbn13 == isbn))
            {
                Console.WriteLine("A book with this ISBN already exists.");
                
                return;
            }

            Console.Write("Title: ");
            string? title = Console.ReadLine();

            Console.Write("Genre (optional): ");
            string? genre = Console.ReadLine();

            Console.Write("Pages (optional): ");
            string? pagesText = Console.ReadLine();
            int? pages = null;
            if (!string.IsNullOrWhiteSpace(pagesText))
            {
                if (int.TryParse(pagesText, out int parsedPages))
                    pages = parsedPages;
                else
                    Console.WriteLine("Invalid pages, will be ignored.");
            }

            Console.Write("Price (optional): ");
            string priceText = Console.ReadLine();
            decimal? price = null;
            if (!string.IsNullOrWhiteSpace(priceText))
            {
                if (decimal.TryParse(priceText, out decimal parsedPrice))
                    price = parsedPrice;
                else
                    Console.WriteLine("Invalid price, will be ignored.");
            }

            Console.Write("Publication date (yyyy-MM-dd, optional): ");
            string pubText = Console.ReadLine();
            DateOnly? pubDate = null;
            if (!string.IsNullOrWhiteSpace(pubText))
            {
                if (DateOnly.TryParse(pubText, out var parsedDate))
                    pubDate = parsedDate;
                else
                    Console.WriteLine("Invalid date, will be ignored.");
            }

            var newBook = new Book
            {
                Isbn13 = isbn,
                Title = title,
                Genre = genre,
                Pages = pages,
                Price = price,
                PublicationDate = pubDate,
                AuthorId = authorId
            };

            context.Books.Add(newBook);
            context.SaveChanges();

            Console.WriteLine("New book added to the catalog.");
            
        }

        static void EditBook()
        {
            Console.Clear();
            Console.WriteLine("=== Edit Book ===\n");

            var books = context.Books.OrderBy(b => b.Title).ToList();
            foreach (var b in books)
            {
                Console.WriteLine($"{b.Isbn13}: {b.Title}");
            }

            Console.Write("\nEnter ISBN of the book to edit: ");
            string? isbn = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(isbn))
            {
                Console.WriteLine("ISBN cannot be empty.");
                
                return;
            }

            var book = context.Books.FirstOrDefault(b => b.Isbn13 == isbn);
            if (book == null)
            {
                Console.WriteLine("Book not found.");
                
                return;
            }

            Console.Write($"Title ({book.Title}): ");
            string? newTitle = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newTitle))
                book.Title = newTitle;

            Console.Write($"Genre ({book.Genre}): ");
            string? newGenre = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newGenre))
                book.Genre = newGenre;

            Console.Write($"Pages ({book.Pages}): ");
            string? pagesText = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(pagesText))
            {
                if (int.TryParse(pagesText, out int newPages))
                    book.Pages = newPages;
                else
                    Console.WriteLine("Invalid pages. Keeping old value.");
            }

            Console.Write($"Price ({book.Price}): ");
            string? priceText = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(priceText))
            {
                if (decimal.TryParse(priceText, out decimal newPrice))
                    book.Price = newPrice;
                else
                    Console.WriteLine("Invalid price. Keeping old value.");
            }

            Console.Write($"Publication date ({book.PublicationDate} - yyyy-MM-dd): ");
            string? dateText = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(dateText))
            {
                if (DateOnly.TryParse(dateText, out var newPubDate))
                    book.PublicationDate = newPubDate;
                else
                    Console.WriteLine("Invalid date. Keeping old value.");
            }

            Console.Write("Change author? (y/n): ");
            var changeAuthor = Console.ReadLine();
            if (changeAuthor?.ToLower() == "y")
            {
                var authors = context.Authors.OrderBy(a => a.AuthorId).ToList();
                foreach (var a in authors)
                {
                    Console.WriteLine($"{a.AuthorId}: {a.FirstName} {a.LastName}");
                }

                Console.Write("Enter new author id: ");
                if (int.TryParse(Console.ReadLine(), out int newAuthorId))
                {
                    var authorExists = context.Authors.Any(a => a.AuthorId == newAuthorId);
                    if (authorExists)
                        book.AuthorId = newAuthorId;
                    else
                        Console.WriteLine("Author not found. Author will not change.");
                }
                else
                {
                    Console.WriteLine("Invalid author id. Author will not change.");
                }
            }

            context.SaveChanges();
            Console.WriteLine("Book updated.");
            
        }

        static void DeleteBook()
        {
            Console.Clear();
            Console.WriteLine("=== Delete Book ===\n");

            var books = context.Books.OrderBy(b => b.Title).ToList();
            foreach (var b in books)
            {
                Console.WriteLine($"{b.Isbn13}: {b.Title}");
            }

            Console.Write("\nEnter ISBN of the book to delete: ");
            string? isbn = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(isbn))
            {
                Console.WriteLine("ISBN cannot be empty.");
                
                return;
            }

            var book = context.Books.FirstOrDefault(b => b.Isbn13 == isbn);
            if (book == null)
            {
                Console.WriteLine("Book not found.");
                
                return;
            }

            bool hasStock = context.StockBalances
                .Any(sb => sb.Isbn13 == isbn && (sb.Quantity ?? 0) > 0);

            if (hasStock)
            {
                Console.WriteLine("Cannot delete book – it still exists in store stock.");
                Console.WriteLine("Remove it from all stores first.");
                
                return;
            }

            Console.Write($"Are you sure you want to delete '{book.Title}'? (y/n): ");
            var confirm = Console.ReadLine();
            if (confirm?.ToLower() != "y")
            {
                Console.WriteLine("Delete cancelled.");
                
                return;
            }

            context.Books.Remove(book);
            context.SaveChanges();
            Console.WriteLine("Book deleted.");
            
        }

        }
    }

