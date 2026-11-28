using static LINQ_Assign_2.Source;
namespace LINQ_Assign_2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1st 
            var results = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);

            foreach (var result in results)
            {
                Console.WriteLine(result);
            }
        }
    }
}
