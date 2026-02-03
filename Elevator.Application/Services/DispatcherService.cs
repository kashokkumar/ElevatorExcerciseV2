
using Elevator.Domain.Entities;

namespace Elevator.Application.Services;

public class DispatcherService
{
    public ElevatorCar SelectElevator(IEnumerable<ElevatorCar> elevators, int floor)
    {
        return elevators
            .Where(e => !e.IsCommitted)
            .OrderBy(e => Math.Abs(e.CurrentFloor - floor))
            .FirstOrDefault()
            ?? elevators.First();
    }

}
