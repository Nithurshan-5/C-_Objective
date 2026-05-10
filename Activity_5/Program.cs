namespace Activity_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter width of rectangle: ");
            double width = double.Parse(Console.ReadLine());

            Console.Write("Enter height of rectangle: ");
            double height = double.Parse(Console.ReadLine());

            double rectangleArea = width * height;

            Console.WriteLine("Rectangle Area: " + rectangleArea);
        }
    }
}
