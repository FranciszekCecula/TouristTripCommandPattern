using System;
using System.Collections.Generic;

namespace TouristTrip
{
    public class VisitMuseumCommand : IVisitTouristAttraction
    {
        private readonly Museum _museum;
        private readonly double _ticketPrice;
        public VisitMuseumCommand(Museum museum, double ticketPrice)
        {
            _museum = museum;
            _ticketPrice = ticketPrice;
        }

        public void Visit()
        {
            _museum.EnterExhibition(_ticketPrice);
        }
    }
}