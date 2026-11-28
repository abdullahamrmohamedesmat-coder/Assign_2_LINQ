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

            //4st 
            var results4 = ProductList.Where(p => p.Category == "seafood").All(p=>p.UnitsInStock>0);

            Console.WriteLine(results4);

            //5st
            int[] ids = { 3, 9, 13, 18 };
            var reuslts5= ids.Contains(9);
            
            Console.WriteLine(reuslts5);

            //foreach (var result in results4)
            //{
            //    Console.WriteLine(result);
            //}


        }
    }
}
