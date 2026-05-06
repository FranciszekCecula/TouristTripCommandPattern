using System;
using System.Collections.Generic;

namespace TouristTrip
{
    public class Program
    {
        static void Main(string[] args)
        {
            Museum louvreMuseum = new Museum();
            Restaurant seasideRestaurant = new Restaurant();
            ViewingTower eiffelTower = new ViewingTower();
            BoatCruise seineCruise = new BoatCruise();
        
    

            TripScheduler shortTrip = new TripScheduler ("Quick Weekend Getaway");
            shortTrip.AddAttraction(new VisitMuseumCommand(louvreMuseum, 15.0));
            shortTrip.AddAttraction(new DineCommand(seasideRestaurant, 20.0));
            shortTrip.AddAttraction(new ClimbTowerCommand(eiffelTower, 2));
            shortTrip.Trip();

            TripScheduler vipTrip = new TripScheduler ("Extended Paris Experience");
            vipTrip.AddAttraction(new VisitMuseumCommand(louvreMuseum, 30.0));
            vipTrip.AddAttraction(new DineCommand(seasideRestaurant, 50.0));
            vipTrip.AddAttraction(new ClimbTowerCommand(eiffelTower, 120));
            vipTrip.AddAttraction(new BoatCruiseCommand(seineCruise, 120));
            vipTrip.Trip();

            TripScheduler budgetTrip = new TripScheduler ("Budget Friendly Tour");
            budgetTrip.AddAttraction(new VisitMuseumCommand(louvreMuseum, 10.0));
            budgetTrip.AddAttraction(new BoatCruiseCommand(seineCruise , 60));
            budgetTrip.Trip();
        }
    }
}