namespace Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager manager = new Manager(1000, "Areen", 180, 10);

            Maintainence maintainence = new Maintainence(1001, "Ali", 182, 8);
            Sales sales = new Sales(1002, "Sara", 172, 9, 0.05m, 10000m);

            Developer developer = new Developer(1003, "Ahmad", 186, 15, true);
            
            Employee[] emp = { manager, maintainence, sales, developer };
            foreach (Employee employee in emp)
            {
                Console.WriteLine("\n----------------------------");
                Console.WriteLine(employee);
            }
        }
    }
}

