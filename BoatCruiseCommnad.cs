using System;
using System.Collections.Generic;

namespace TouristTrip
{
    public class BoatCruiseCommand : IVisitTouristAttraction
    {
        private readonly BoatCruise _cruise;
        private readonly int _duration;

        public BoatCruiseCommand(BoatCruise cruise, int duration)
        {
            _cruise = cruise;
            _duration = duration;
        }
        
        public void Visit()
        {
            _cruise.Sail(_duration);
        }
    }
}