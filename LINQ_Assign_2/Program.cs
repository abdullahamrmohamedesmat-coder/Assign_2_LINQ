using static LINQ_Assign_2.Source;
namespace LINQ_Assign_2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1st 
            var results = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);


            //2st
            var results2 = ProductList.Skip(5).Take(5);


            //3st 
            var results3 =ProductList.Where(p=>p.UnitPrice < 25).OrderBy(p=>p.UnitPrice);
            foreach (var result in results3)
            {
                Console.WriteLine(result);
            }


        }
    }
}
