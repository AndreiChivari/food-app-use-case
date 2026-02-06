using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace food_order_use_case
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FoodService order1 = new FoodService();

            order1.ComandaMancare(25, 35, 10, 50);

        }
    }
}
