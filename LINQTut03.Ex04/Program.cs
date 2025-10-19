using LINQTut03.Shared;
using System.ComponentModel.DataAnnotations;

namespace LINQTut03.Ex04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var employees = Repository.LoadEmployees();

            var empMale = employees.Where(x => x.Gender == "male");

            empMale.Print("Male Employees");

            var empMaleInHRDepartment =
                empMale.Where(x => x.Department.ToLower() == "hr");

            empMaleInHRDepartment.Print("Male Employees in HR Department");

            Console.ReadKey();
        }
    }
}
