using System.Collections;

namespace LINQTut03.Ex02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ArrayList arrayList = new ArrayList { 1, true, DateTime.Now };
            //var query = arrayList.Where(); // Error: as ArrayList does not implement IEnumerable<T>

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            IEnumerable<int> evenNumbers = numbers.Where(x => x % 2 == 0); // Query Creation

            numbers.Add(10);
            numbers.Add(12);
            numbers.Remove(4);

            // Opinion 1 → 2, 4, 6, 8      => This is wrong answer
            // Opinion 2 → 2, 6, 8, 10, 12 => This is correct answer
            foreach (var item in evenNumbers) // Query Execution
            {
                Console.WriteLine(item); 
            }

            Console.ReadKey();
        }
    }
}
