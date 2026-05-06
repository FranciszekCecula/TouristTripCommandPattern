using System;
using System.Collections.Generic;

namespace TouristTrip
{
    public class TripScheduler
    {
        private readonly List<IVisitTouristAttraction>_itinerary = new List<IVisitTouristAttraction>();
        private readonly string _tripName;

        public TripScheduler(string tripName)
        {
            _tripName = tripName;
        }
        public void AddAttraction(IVisitTouristAttraction attraction)
        {
            _itinerary.Add(attraction);
        }
        public void Trip()
        {
            Console.WriteLine($"\n=== Starting Trip: {_tripName}===");
            foreach (var attraction in _itinerary)
            {
                attraction.Visit();
            }
            Console.WriteLine($"=== Trip: {_tripName} Finished ===\n");
        }
    }
}