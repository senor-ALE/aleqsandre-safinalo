//namespace BookApp
//{
//    public class Book
//    {
//        public string Title { get; private set; }
//        public string Author { get; private set; }
//        public int Year { get; private set; }

//        public Book()
//        {

//        }

//        public Book(string title, string author, int year)
//        {
//            Title = title;
//            Author = author;
//            Year = year;
//        }

//        public void ShowInfo()
//        {
//            Console.WriteLine($"Title: {Title}, Author: {Author}, Year: {Year}");
//        }
//    }
//}

//-------------------------------------------------------------------------------------------------


//namespace BookApp
//{
//    public class Book
//    {
//        public string Title { get; set; } 
//        public string Author { get; set; }
//        public int Year { get; set; }       

//        public Book() { }  

//        public Book(string title, string author, int year)
//        {
//            Title = title;
//            Author = author;
//            Year = year;
//        }

//        public void ShowInfo()
//        {
//            Console.WriteLine($"Title: {Title}, Author: {Author}, Year: {Year}");
//        }
//    }
//}


//-------------------------------------------------------------------------------------------------

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book() { }

    public Book(int id, string title, string author, int year)
    {
        Id = id;
        Title = title;
        Author = author;
        Year = year;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"ID: {Id}, Title: {Title}, Author: {Author}, Year: {Year}");
    }
}
