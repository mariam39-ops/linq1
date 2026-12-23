using System.ComponentModel;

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

        }
    }
}
