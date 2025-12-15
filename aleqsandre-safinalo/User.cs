namespace BookApp
{
    public class User
    {
        public string Username { get; set; }
        public string Email { get; set; }

        public User() { }

        public User(string username, string email)
        {
            Username = username;
            Email = email;
        }

        public void ShowProfile()
        {
            Console.WriteLine("\n---- User Profile ----");
            Console.WriteLine($"Username: {Username}");
            Console.WriteLine($"Email: {Email}");
        }
    }
}
