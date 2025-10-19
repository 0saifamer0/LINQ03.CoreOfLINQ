using LINQTut03.Shared;

namespace LINQTut03.Ex01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var employees = Repository.LoadEmployees();

            var femaleWithFnameStartsWithS_01 = employees
                .Filter(e => e.Gender == "female" && e.FirstName.ToLowerInvariant().StartsWith('s'));

            femaleWithFnameStartsWithS_01.Print("Females With Fname Starts With S using Filter()");


            var femaleWithFnameStartsWithS_02 = employees
                .Where(e => e.Gender == "female" && e.FirstName.ToLowerInvariant().StartsWith('s'));

            femaleWithFnameStartsWithS_02.Print("Females With Fname Starts With S using Where()");

            Console.ReadKey();
        }
    }
}
