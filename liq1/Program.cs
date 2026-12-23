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
            Console.WriteLine("------------------------------------------------");
            var nameProuduct = Source.ProductList.Select(productN => productN.ProductName);
            foreach(var n in nameProuduct)
            {
                Console.WriteLine(n);
            }

            //q3 

            Console.WriteLine("------------------------------------------------");
            var sourt = Source.ProductList.OrderBy(p =>p.UnitPrice);
            foreach(var s in sourt)
            {
                Console.WriteLine($"{s.ProductName},{s.UnitPrice}");
            }
            //q4
            Console.WriteLine("------------------------------------------------");
            var allProuduct = Source.ProductList.Where(u => u.UnitPrice >= 10 && u.UnitPrice <= 30);
            foreach (var a in allProuduct)
            {
                Console.WriteLine($"{a.ProductName}{a.UnitPrice}");
            }

        }
    }
}
