using System;
using System.Collections.Generic;

namespace TouristTrip
{
    public class ClimbTowerCommand : IVisitTouristAttraction
    {
        private readonly ViewingTower _tower;
        private readonly int _floor;
        public ClimbTowerCommand(ViewingTower tower, int floor)
        {
            _tower = tower;
            _floor = floor;
        }
        public void Visit()
        {
            _tower.Climb(_floor);
        }
    }
}