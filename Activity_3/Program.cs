namespace Activity_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ask user for Celsius temperature
            Console.Write("Enter temperature in Celsius: ");
            string input = Console.ReadLine();

            double celsius;

            // Correct TryParse syntax
            if (double.TryParse(input, out  celsius))
            {
                double fahrenheit = (celsius * 9 / 5) + 32;
                Console.WriteLine(celsius + "°C is equal to " + fahrenheit + "°F");
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
            }


               
        }
    }
}

