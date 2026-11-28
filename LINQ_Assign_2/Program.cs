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

            //6st
            var results6= ProductList.GroupBy(p => p.Category).Select(g => new { Category = g.Key, Count = g.Count() });

            //7st
            var results7 = ProductList.GroupBy(p => p.Category).Select(g => new { Category = g.Key, ProductsNames = g.Select(p => p.ProductName) });


            //8st

            var results8 = ProductList.GroupBy(p => p.Category).Where(g => g.Count() > 3).Select(g => new { Category = g.Key, Count = g.Count() });
            foreach (var g in results8)
            {
                Console.WriteLine($"{g.Category} has {g.Count} products");
            }


        }
    }
}
