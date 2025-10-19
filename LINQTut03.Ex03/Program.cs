using LINQTut03.Shared;

namespace LINQTut03.Ex03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            // Using Extension Method Syntax
            var evenNumbersUsingExtensionMethodSyntax =
                numbers.Where(x => x % 2 == 0);

            // Using Static Method Syntax
            var evenNumbersUsingStaticMethodSyntax =
                Enumerable.Where(numbers, x => x % 2 == 0);

            // Using Query Syntax 
            var evenNumbersUsingQuerySyntax = 
                from n in numbers
                where n % 2 == 0
                select n;

            evenNumbersUsingExtensionMethodSyntax.Print("evenNumbersUsingExtensionMethodSyntax");
            evenNumbersUsingExtensionMethodSyntax.Print("evenNumbersUsingStaticMethodSyntax");
            evenNumbersUsingExtensionMethodSyntax.Print("evenNumbersUsingQuerySyntax");

            Console.ReadKey();
        }
    }
}
