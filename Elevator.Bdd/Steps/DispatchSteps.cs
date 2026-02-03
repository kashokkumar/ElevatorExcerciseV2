using Elevator.Application.Models;
using Elevator.Application.Services;
using Reqnroll;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Elevator.Bdd.Steps;

[Binding]
public class DispatchSteps
{
    private ElevatorEngine _engine = null!;
    private readonly HashSet<int> _assignedElevators = new();

    [Given("all elevators are idle")]
    public void GivenAllElevatorsAreIdle()
    {
        _engine = new ElevatorEngine();
    }

    [When("hall calls are placed on floor {int}, {int} and {int}")]
    public void WhenHallCallsArePlaced(int f1, int f2, int f3)
    {
        _engine.Enqueue(new ElevatorRequest(null, f1));
        _engine.Enqueue(new ElevatorRequest(null, f2));
        _engine.Enqueue(new ElevatorRequest(null, f3));

        // Advance simulation and track assignments
        for (int i = 0; i < 5; i++)
        {
            _engine.Tick();

            if (_engine.LastAssignedElevatorId.HasValue)
            {
                _assignedElevators.Add(_engine.LastAssignedElevatorId.Value);
            }
        }

    }

    [Then("different elevators should be assigned")]
    public void ThenDifferentElevatorsShouldBeAssigned()
    {
        Assert.True(
     _assignedElevators.Count >= 2,
     $"Expected multiple elevators to be assigned, but got {_assignedElevators.Count}"
 );
    }

    [Given("an elevator is at floor {int}")]
    public void GivenElevatorAtFloor(int floor)
    {
        _engine = new ElevatorEngine();
        var car = _engine.Cars.First();
        car.AssignTarget(floor);
        _engine.Tick(); // settle
    }

    [When("destination floors {int} and {int} are selected")]
    public void WhenDestinationsSelected(int f1, int f2)
    {
        _engine.Enqueue(new ElevatorRequest(1, f1));
        _engine.Enqueue(new ElevatorRequest(1, f2));

        for (int i = 0; i < 5; i++)
            _engine.Tick();
    }

    [Then("the elevator should only move upwards")]
    public void ThenElevatorMovesUpwards()
    {
        var car = _engine.Cars.First();
        Assert.True(car.Direction != Elevator.Domain.Enums.Direction.Down);
    }

}
