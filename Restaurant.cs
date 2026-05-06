using System;
using System.Collections.Generic;

namespace TouristTrip
{
    public class Restaurant
    {
        public void Dine(double mealPrice)
        {
            if (mealPrice < 30)
            {
                Console.WriteLine($"[Restaurant] Dining with a regular meal for ${mealPrice}");
            }
            else
            {
                Console.WriteLine($"[Restaurant] Dining with a gourmet meal for ${mealPrice}");
            }
        }
    }
}