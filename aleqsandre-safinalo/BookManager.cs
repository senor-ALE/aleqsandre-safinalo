//using System;
//using System.Collections.Generic;
//using System.Xml.Serialization;

//namespace BookApp
//{
//    internal class BookManager
//    {
//        private List<Book> books = new List<Book>();

//        public void Run()
//        {
//            while (true)
//            {
//                ShowMenu();
//                string choice = Console.ReadLine();

//                switch (choice)
//                {
//                    case "1":
//                        AddBook();
//                        break;
//                    case "2":
//                        ShowBooks();
//                        break;
//                    case "3":
//                        SearchBook();
//                        break;
//                    case "4":
//                        Exit();
//                        return;
//                    default:
//                        InvalidChoice();
//                        break;
//                }
//            }
//        }

//        private void ShowMenu()
//        {
//            Console.WriteLine("\n1. Add Book  2. Show All  3. Search by Title  4. Exit");
//            Console.Write("Choose: ");
//        }

//        private void AddBook()
//        {
//            Console.Write("Title: ");
//            string title = Console.ReadLine();

//            while (string.IsNullOrWhiteSpace(title))
//            {
//                Console.Write("Title cannot be empty! Enter again: ");
//                title = Console.ReadLine();
//            }

//            Console.Write("Author: ");
//            string author = Console.ReadLine();

//            while (string.IsNullOrWhiteSpace(author))
//            {
//                Console.Write("Author cannot be empty! Enter again: ");
//                author = Console.ReadLine();
//            }

//            Console.Write("Year: ");
//            int year;
//            while (!int.TryParse(Console.ReadLine(), out year) || year < 0)
//            {
//                Console.Write("Invalid year! Enter again: ");
//            }

//            books.Add(new Book(title, author, year));
//            Console.WriteLine("Book added!");

//        }

//        private void ShowBooks()
//        {
//            if (books.Count == 0)
//            {
//                Console.WriteLine("No books added yet.");
//                return;
//            }

//            Console.WriteLine("\nBook List:");
//            foreach (var b in books)
//                b.ShowInfo();
//        }

//        private void SearchBook()
//        {
//            Console.Write("Enter book title: ");
//            string title = Console.ReadLine();

//            var found = books.Find(b => b.Title.ToLower() == title.ToLower());

//            if (found == null)
//                Console.WriteLine("Book not found.");
//            else
//            {
//                Console.WriteLine("Found:");
//                found.ShowInfo();
//            }
//        }

//        private void Exit()
//        {
//            Console.WriteLine("Goodbye!");
//        }

//        private void InvalidChoice()
//        {
//            Console.WriteLine("Invalid choice! Try again.");
//        }
//    }
//}



//-------------------------------------------------------------------------------
//--------------------------------------------------------------------------------


//using System;
//using System.Collections.Generic;
//using System.Xml.Serialization;
//using System.IO;

//namespace BookApp
//{
//    internal class BookManager
//    {
//        private List<Book> books = new List<Book>();


//        public BookManager()
//        {
//            LoadFromXml();
//        }

//        public void Run()
//        {
//            while (true)
//            {
//                ShowMenu();
//                string choice = Console.ReadLine()!;

//                switch (choice)
//                {
//                    case "1":
//                        AddBook();
//                        break;
//                    case "2":
//                        ShowBooks();
//                        break;
//                    case "3":
//                        SearchBook();
//                        break;
//                    case "4":
//                        RemoveBook();
//                        break;
//                    case "5":
//                        Exit();
//                        return;
//                    default:
//                        InvalidChoice();
//                        break;
//                }
//            }
//        }

//        private void ShowMenu()
//        {
//            Console.WriteLine("\n1. Add Book  2. Show All  3. Search by Title 4.Delete  5. Exit");
//            Console.Write("Choose: ");
//        }
//        //----------------------------------------------------------------------------------------------
//        private void AddBook()
//        {
//            Console.Write("Title: ");
//            string title = Console.ReadLine()!;

//            while (string.IsNullOrWhiteSpace(title) || books.Any(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase)))
//            {
//                if (string.IsNullOrWhiteSpace(title))
//                {
//                    Console.Write("Title cannot be empty! Enter again: ");
//                }
//                else
//                {
//                    Console.Write($"A book with the title \"{title}\" already exists! Choose another title: ");
//                }

//                title = Console.ReadLine()!;
//            }

//            Console.Write("Author: ");
//            string author = Console.ReadLine()!;

//            while (string.IsNullOrWhiteSpace(author))
//            {
//                Console.Write("Author cannot be empty! Enter again: ");
//                author = Console.ReadLine()!;
//            }

//            Console.Write("Year: ");
//            int year;
//            while (!int.TryParse(Console.ReadLine(), out year) || year < 0)
//            {
//                Console.Write("Invalid year! Enter again: ");
//            }

//            books.Add(new Book(title, author, year));
//            SaveToXml();

//            Console.WriteLine("Book added and saved!");
//        }

//        private void ShowBooks()
//        {
//            if (books.Count == 0)
//            {
//                Console.WriteLine("No books added yet.");
//                return;
//            }

//            Console.WriteLine("\nBook List:");
//            foreach (var b in books)
//                b.ShowInfo();
//        }
//        //----------------------------------------------------------------------------------------------
//        private void SearchBook()
//        {
//            Console.Write("Enter book title: ");
//            string title = Console.ReadLine()!;

//            var found = books.Find(b => b.Title.ToLower() == title.ToLower());

//            if (found == null)
//                Console.WriteLine("Book not found.");
//            else
//            {
//                Console.WriteLine("Found:");
//                found.ShowInfo();
//            }
//        }

//        private void Exit()
//        {

//            SaveToXml();
//            Console.WriteLine("Books saved. Goodbye!");
//        }

//        private void InvalidChoice()
//        {
//            Console.WriteLine("Invalid choice! Try again.");
//        }

//        //-------------------------------------------------
//        private void RemoveBook()
//        {
//            Console.Write("Enter title of book to remove: ");
//            string title = Console.ReadLine()!;

//            while (string.IsNullOrWhiteSpace(title))
//            {
//                Console.Write("Title cannot be empty! Enter again: ");
//                title = Console.ReadLine()!;
//            }


//            Book bookToRemove = books.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase))!;

//            if (bookToRemove == null)
//            {
//                Console.WriteLine("Book not found!");
//                return;
//            }


//            books.Remove(bookToRemove);


//            SaveToXml();

//            Console.WriteLine("Book removed successfully!");
//        }



//        //--------------------------------------------------
//        private void SaveToXml()
//        {
//            XmlSerializer serializer = new XmlSerializer(typeof(List<Book>));
//            Directory.CreateDirectory("Data"); 

//            using (FileStream fs = new FileStream("Data/books.xml", FileMode.Create))
//            {
//                serializer.Serialize(fs, books);
//            }
//        }

//        private void LoadFromXml()
//        {
//            if (!File.Exists("Data/books.xml"))
//            {
//                books = new List<Book>();
//                return;
//            }

//            XmlSerializer serializer = new XmlSerializer(typeof(List<Book>));

//            using (FileStream fs = new FileStream("Data/books.xml", FileMode.Open))
//            {
//                books = (List<Book>)serializer.Deserialize(fs)!;
//            }
//        }
//    }
//}



//--------------------------------------------------------------------------------
//--------------------------------------------------------------------------------
using BookApp;


using BookApp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;



namespace BookApp
{
    internal class BookManager
    {
        private List<Book> books = new List<Book>();
        private User? currentUser;

        public BookManager()
        {
            LoadFromXml();
        }

        public void Run()
        {
            while (true)
            {
                ShowMenu();
                string choice = Console.ReadLine()!;

                switch (choice)
                {
                    case "1":
                        AddBook();
                        break;
                    case "2":
                        ShowBooks();
                        break;
                    case "3":
                        SearchBook();
                        break;
                    case "4":
                        RemoveBook();
                        break;
                    case "5":
                        ShowProfile();
                        break;
                    case "6":
                        Register();
                        break;
                    case "7":
                        Login();
                        break;
                    case "8":
                        Exit();
                        return;
                    default:
                        InvalidChoice();
                        break;
                }

            }
        }

        private void ShowMenu()
        {
            Console.WriteLine("\n1. Add Book  |  2. Show All  |  3. Search by ID  |  4. Delete by ID");
            Console.WriteLine("5. Profile   |  6. Register   |  7. Login        |  8. Exit");
            Console.Write("Choose: ");
        }


        // --------------------------------------------------------------------
        // Generate Unique ID
        private int GetNextId()
        {
            if (books.Count == 0)
                return 1;

            return books.Max(b => b.Id) + 1;
        }

        // --------------------------------------------------------------------
        private void AddBook()
        {
            Console.Write("Title: ");
            string title = Console.ReadLine()!;

            while (string.IsNullOrWhiteSpace(title))
            {
                Console.Write("Title cannot be empty! Enter again: ");
                title = Console.ReadLine()!;
            }

            Console.Write("Author: ");
            string author = Console.ReadLine()!;
            while (string.IsNullOrWhiteSpace(author))
            {
                Console.Write("Author cannot be empty! Enter again: ");
                author = Console.ReadLine()!;
            }

            Console.Write("Year: ");
            int year;
            while (!int.TryParse(Console.ReadLine(), out year) || year < 0)
            {
                Console.Write("Invalid year! Enter again: ");
            }

            int id = GetNextId();

            books.Add(new Book(id, title, author, year));
            SaveToXml();

            Console.WriteLine($"Book added! Assigned ID = {id}");
        }

        // --------------------------------------------------------------------
        private void ShowBooks()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("No books added yet.");
                return;
            }

            Console.WriteLine("\nBook List:");
            foreach (var b in books)
                b.ShowInfo();
        }

        // --------------------------------------------------------------------
        private void SearchBook()
        {
            Console.Write("Enter book ID: ");
            int id;

            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.Write("Invalid ID! Enter again: ");
            }

            var found = books.FirstOrDefault(b => b.Id == id);

            if (found == null)
                Console.WriteLine("Book not found.");
            else
            {
                Console.WriteLine("Found:");
                found.ShowInfo();
            }
        }

        // --------------------------------------------------------------------
        private void RemoveBook()
        {
            Console.Write("Enter book ID to remove: ");
            int id;

            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.Write("Invalid ID! Enter again: ");
            }

            Book bookToRemove = books.FirstOrDefault(b => b.Id == id);

            if (bookToRemove == null)
            {
                Console.WriteLine("Book not found!");
                return;
            }

            books.Remove(bookToRemove);
            SaveToXml();

            Console.WriteLine("Book removed successfully!");
        }
        //-------------------------------------------------------------------
        private void Register()
        {
            Console.Write("Choose Username: ");
            string username = Console.ReadLine()!;

            while (string.IsNullOrWhiteSpace(username))
            {
                Console.Write("Username cannot be empty! Enter again: ");
                username = Console.ReadLine()!;
            }

            Console.Write("Email: ");
            string email = Console.ReadLine()!;

            while (string.IsNullOrWhiteSpace(email))
            {
                Console.Write("Email cannot be empty! Enter again: ");
                email = Console.ReadLine()!;
            }

            currentUser = new User(username, email);
            SaveUser();

            Console.WriteLine("Registration successful!");
        }

        private void Login()
        {
            if (!File.Exists("Data/user.xml"))
            {
                Console.WriteLine("No registered user found! Register first.");
                return;
            }

            LoadUser();

            if (currentUser != null)
            {
                Console.WriteLine($"Welcome back, {currentUser.Username}!");
            }
        }

        private void ShowProfile()
        {
            if (currentUser == null)
            {
                Console.WriteLine("You must log in first!");
                return;
            }

            currentUser.ShowProfile();
        }

        // --------------------------------------------------------------------
        private void Exit()
        {
            SaveToXml();
            Console.WriteLine("Books saved. Goodbye!");
        }

        private void InvalidChoice()
        {
            Console.WriteLine("Invalid choice! Try again.");
        }

        // --------------------------------------------------------------------
        private void SaveToXml()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Book>));
            Directory.CreateDirectory("Data");

            using (FileStream fs = new FileStream("Data/books.xml", FileMode.Create))
            {
                serializer.Serialize(fs, books);
            }
        }

        private void LoadFromXml()
        {
            if (!File.Exists("Data/books.xml"))
            {
                books = new List<Book>();
                return;
            }

            XmlSerializer serializer = new XmlSerializer(typeof(List<Book>));

            using (FileStream fs = new FileStream("Data/books.xml", FileMode.Open))
            {
                books = (List<Book>)serializer.Deserialize(fs)!;
            }
        }
        private void SaveUser()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(User));
            Directory.CreateDirectory("Data");

            using (FileStream fs = new FileStream("Data/user.xml", FileMode.Create))
            {
                serializer.Serialize(fs, currentUser);
            }
        }

        private void LoadUser()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(User));

            using (FileStream fs = new FileStream("Data/user.xml", FileMode.Open))
            {
                currentUser = (User)serializer.Deserialize(fs)!;
            }
        }

    }
}














