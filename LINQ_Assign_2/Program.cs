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

            //9st
            var results9 = from p in CustomerList
                           group p by p.Country into g
                           where g.Count() > 3
                           select  new{
                           
                             country = g.Key,
                              count = g.Count(),
                              TotalOrdervalue = g.Sum(c => c.Orders.Sum(o => o.Total))
                           
                           };

            //10st
            //var result10 = ProductList.Sum(p => p.UnitsInStock);
            //Console.WriteLine(result10);

            //11st
            //var Expensive = ProductList.Max(p=>p.UnitPrice);
            //Console.WriteLine(Expensive);


            //var cheapest = ProductList.Min(p => p.UnitPrice);
            //Console.WriteLine(cheapest);

            //12st
            var result12 = ProductList.Select(p=>p.Category).Distinct();

            //13st
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            var resultSet = setA.Except(setB);
            var result13 = ProductList.Select(p => p.ProductID).Intersect(resultSet);

            foreach (var item in result13)
            {
                Console.WriteLine(item);
            }

            //14st 
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            var resultCountries= list1.Except(list2, StringComparer.OrdinalIgnoreCase);

            //15st 
            Dictionary<int,Product> ProductDict = ProductList.ToDictionary(p => p.ProductID);

            Console.WriteLine(ProductDict[18]);

            //16st
            var result17 = ProductList.FirstOrDefault(p=>p.UnitPrice>500);
            Console.WriteLine(result17);

            //17st

            var result_17 = Enumerable.Range(1, 10).Select(i => new { Multi = i, result = 7 * i });
            var result19 = Enumerable.Range(1, 30).Where(i => i % 2 == 0);
            Console.WriteLine(string.Join(", ", result19));


            foreach (var item in result_17)
            {
                Console.WriteLine(item);
            }

            //20st
            var productNames=ProductList.Select(p => p.ProductName).Take(3);
            var customerCompany=CustomerList.Select(c => c.CustomerName).Take(3);   
            var result20 = productNames.Concat(customerCompany);


            //21st
            var result21 = ProductList.Zip(CustomerList, (p, c) => $"{p.ProductName} - {c.CustomerName}");
            foreach (var item in result20)
            {
                Console.WriteLine(item);
            }
        }
    }
}
