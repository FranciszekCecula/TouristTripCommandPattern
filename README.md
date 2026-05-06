# Tourist Trip Simulation - Command Design Pattern 

## Project Overview
This project is a simple C# implementation of the **Command design pattern**, simulating a city tour. It demonstrates how to encapsulate a request as an object, thereby letting you parameterize clients with different requests and queue or log requests.

## Design Components
The simulation follows the classic Command pattern structure:
* **Command Interface (`IVisitTouristAttraction`):** Declares an interface for executing an operation.
* **Concrete Commands:** Implementation of the interface that links a specific **Receiver** to a set of parameters (e.g., ticket prices, durations, or menu items).
* **Receivers (`Museum`, `Restaurant`, `ViewingTower`, `BoatCruise`):** The actual logic/objects that know how to perform the work.
* **Invoker (`TripScheduler`):** Asks the command to carry out the request by iterating through a stored list of operations.
* **Client (`Program`):** Creates concrete command objects and sets their receivers.

## Features
* **Encapsulated Parameters:** Parameters like entrance fees or trip durations are stored within the command objects.
* **Dynamic Itineraries:** Three distinct scenarios demonstrate different trip flows:
    1. **Quick Weekend:** Budget-friendly and fast-paced.
    2. **VIP Luxury:** Premium parameters and high-end locations.
    3. **Lazy Afternoon:** Focused on relaxation and local food.
* **Loose Coupling:** The `TripScheduler` (Invoker) has no knowledge of the internal logic of the attractions; it only triggers the `Visit()` method.

## How to Run
1. Ensure you have the **.NET SDK** installed.
2. Navigate to the project folder.
3. Run the simulation:
   ```bash
   dotnet run