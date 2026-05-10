namespace Activity_4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Get first number
            Console.Write("Enter first number: ");
            int num1 = int.Parse(Console.ReadLine());

            // Get second number
            Console.Write("Enter second number: ");
            int num2 = int.Parse(Console.ReadLine());

            // Calculations
            int sum = num1 + num2;
            int difference = num1 - num2;
            int product = num1 * num2;

            // Quotient (double for decimal result)
            double quotient = (double)num1 / num2;

            // Output
            Console.WriteLine("\n--- Results ---");
            Console.WriteLine("Sum: " + sum);
            Console.WriteLine("Difference: " + difference);
            Console.WriteLine("Product: " + product);
            Console.WriteLine("Quotient: " + quotient);



        }
    }
}
