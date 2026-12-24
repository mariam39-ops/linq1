using System.ComponentModel;
using System.Security.AccessControl;

namespace liq1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //q1
            var seefood = Source.ProductList.Where(product => product.Category == "Seafood");
            foreach( var s in seefood)
            {
                Console.WriteLine($"{s.ProductName}{s.UnitPrice} ");
            }
            //q2
            Console.WriteLine("------------------------------------------------2");
            var nameProuduct = Source.ProductList.Select(productN => productN.ProductName);
            foreach(var n in nameProuduct)
            {
                Console.WriteLine(n);
            }

            //q3 

            Console.WriteLine("------------------------------------------------3");
            var sourt = Source.ProductList.OrderBy(p =>p.UnitPrice);
            foreach(var s in sourt)
            {
                Console.WriteLine($"{s.ProductName},{s.UnitPrice}");
            }
            //q4
            Console.WriteLine("------------------------------------------------4");
            var allProuduct = Source.ProductList.Where(u => u.UnitPrice >= 10 && u.UnitPrice <= 30);
            foreach (var a in allProuduct)
            {
                Console.WriteLine($"{a.ProductName}{a.UnitPrice}");
            }
            //q5 
            Console.WriteLine("------------------------------------------------5");

            var stock = Source.ProductList.Where(s => s.UnitsInStock > 0 && s.Category == "Spices & Condiments");
            foreach(var s in stock)
            {
                Console.WriteLine($"{s.Category} , {s.UnitsInStock}");

            }
            //q6
            Console.WriteLine("------------------------------------------------6");
            var pro=Source.ProductList.Select(pr=>new { pr.ProductName,pr.UnitPrice,stock=pr.UnitsInStock>0?"Avaliable":"out of stock"});
            foreach(var pr in pro)
            {
                Console.WriteLine($"{pr.ProductName},{pr.UnitPrice},{pr.stock}");
            }
            //q7
            Console.WriteLine("------------------------------------------------7");
            var print = Source.ProductList.Select((pri, Index) => $"{Index+1}{ pri.ProductName }");
            foreach(var p in print)
            {
                Console.WriteLine(p);
            }
            //q8
            Console.WriteLine("------------------------------------------------8");
            var sortA = Source.ProductList.OrderBy(s => s.Category).ThenByDescending(s => s.UnitPrice);
            foreach(var s in sortA)
            {
                Console.WriteLine($"{s.ProductName}:{s.Category}:{s.UnitPrice}");
            }
            //q9
            Console.WriteLine("------------------------------------------------9");
            var get = Source.ProductList.Where(n => n.Category == "Beverages").OrderByDescending(n => n.UnitsInStock);
            foreach(var e in get)
            {
                Console.WriteLine($" {e.ProductName},{e.UnitsInStock}");
            }
            //q10
            Console.WriteLine("------------------------------------------------10");
            var sntax = from u in Source.CustomerList
                        from o in u.Orders
                        where o.OrderDate.Year >= 1997
                        select new { u.CustomerID, o.OrderDate };
            //q11
            Console.WriteLine("------------------------------------------------11");
            var result = Source.ProductList .Select((p, index) => $"{index + 1}. {p.ProductName}");

            foreach (var line in result)
            {
                Console.WriteLine(line);
            }
        }
    }
}
