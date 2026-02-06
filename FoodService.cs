using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace food_order_use_case
{
    public class FoodService
    {
        private double CalculeazaTotal (params double[] produse)
        {
            double total = 0;

            foreach (double produs in produse)
            {
                total += produs;
            }

            return total;
        }

        private double AplicareVip(double total)
        {
            return total * 0.9;
        }

        public void ComandaMancare(params double[] produse)
        {
            double total = CalculeazaTotal(produse);

            if(total > 100)
            {
                Console.WriteLine("[EXTEND] >> Se aplica Discount VIP");
                Console.WriteLine($"Total initial: {total}");
                total = AplicareVip(total);
            }

            Console.WriteLine($"Total final de plata: {total} lei!");
        }
    }
}
