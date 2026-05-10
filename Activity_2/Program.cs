namespace Activity_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // User input
            Console.Write("Enter First Name: ");
            string firstName = Console.ReadLine();

            Console.Write("Enter Last Name: ");
            string lastName = Console.ReadLine();

            Console.Write("Enter Favorite Color: ");
            string favoriteColor = Console.ReadLine();

            // Output
            Console.WriteLine();
            Console.WriteLine("User Bio");
            Console.WriteLine("__________________________________________");
            Console.WriteLine();
            Console.WriteLine(firstName + " " + lastName + "'s favorite color is " + favoriteColor + ".");
        }
    }
}
