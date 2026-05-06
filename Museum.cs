using System;
using System.Collections.Generic;   

namespace TouristTrip
{
    public class Museum
    {
        public void EnterExhibition(double ticketPrice)
        {
            if (ticketPrice < 20)
            {
                Console.WriteLine($"[Museum] Entering with a student discount for ${ticketPrice}");
            }
            else
            {
                Console.WriteLine($"[Museum] Entering with a regular ticket for ${ticketPrice}");
            }
        }
    }
}