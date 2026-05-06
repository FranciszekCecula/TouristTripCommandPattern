using System;
using System.Collections.Generic;

namespace TouristTrip
{
    public class DineCommand : IVisitTouristAttraction
    {
        private readonly Restaurant _restaurant;
        private readonly double _mealPrice;
        public DineCommand(Restaurant restaurant, double mealPrice)
        {
            _restaurant = restaurant;
            _mealPrice = mealPrice;
        }

        public void Visit()
        {
            _restaurant.Dine(_mealPrice);
        }
    }
}