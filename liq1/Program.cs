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



        }
    }
}
