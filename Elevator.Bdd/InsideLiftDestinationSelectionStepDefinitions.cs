using Elevator.Application.Models;
using Elevator.Application.Services;
using Elevator.Domain.Enums;
using Reqnroll;
using System.Linq;
using Xunit;

namespace Elevator.Bdd.Steps;

[Binding]
public class InsideLiftSteps
{
    private ElevatorEngine _engine = null!;
    private int _initialFloor;

    [Given("elevator {int} is idle at floor {int}")]
    public void GivenElevatorIsIdleAtFloor(int elevatorId, int floor)
    {
        _engine = new ElevatorEngine();

        var car = _engine.Cars.First(c => c.Id == elevatorId);

        // Direct state setup for test (allowed in BDD setup)
        typeof(Elevator.Domain.Entities.ElevatorCar)
            .GetProperty("CurrentFloor")!
            .SetValue(car, floor);

        typeof(Elevator.Domain.Entities.ElevatorCar)
            .GetProperty("Direction")!
            .SetValue(car, Elevator.Domain.Enums.Direction.Idle);

        typeof(Elevator.Domain.Entities.ElevatorCar)
            .GetProperty("TargetFloor")!
            .SetValue(car, null);

        typeof(Elevator.Domain.Entities.ElevatorCar)
            .GetProperty("IsCommitted")!
            .SetValue(car, false);

        typeof(Elevator.Domain.Entities.ElevatorCar)
            .GetProperty("JustAssigned")!
            .SetValue(car, false);
    }


    [When("passenger selects floor {int} inside the lift")]
    public void WhenPassengerSelectsFloorInsideTheLift(int destinationFloor)
    {
        // Inside-lift request → elevatorId is specified
        _engine.Enqueue(new ElevatorRequest(1, destinationFloor));

        // Advance simulation so assignment + movement occurs
        for (int i = 0; i < 3; i++)
        {
            _engine.Tick();
        }
    }

    [Then("elevator {int} should move towards floor {int}")]
    public void ThenElevatorShouldMoveTowardsFloor(int elevatorId, int destinationFloor)
    {
        var car = _engine.Cars.First(c => c.Id == elevatorId);

        if (destinationFloor > _initialFloor)
        {
            Assert.Equal(Direction.Up, car.Direction);
        }
        else
        {
            Assert.Equal(Direction.Down, car.Direction);
        }
    }
}
