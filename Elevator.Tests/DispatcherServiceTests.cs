using Elevator.Application.Services;
using Elevator.Domain.Entities;
using Xunit;

public class DispatcherServiceTests
{
    [Fact]
    public void Assigns_Closest_Idle_Elevator()
    {
        var dispatcher = new DispatcherService();
        var e1 = new ElevatorCar(1);
        var e2 = new ElevatorCar(2);
        e2.AssignTarget(1); // busy

        var selected = dispatcher.SelectElevator(new[] { e1, e2 }, 5);

        Assert.Equal(1, selected.Id);
    }

    [Fact]
    public void Selects_Only_Idle_Elevator_When_All_Are_Idle()
    {
        var dispatcher = new DispatcherService();
        var e1 = new ElevatorCar(1);
        var e2 = new ElevatorCar(2);

        var selected = dispatcher.SelectElevator(new[] { e1, e2 }, 3);

        Assert.NotNull(selected);
        Assert.True(selected.IsIdle);
    }

    [Fact]
    public void Skips_Busy_Elevators_And_Selects_Closest_Idle()
    {
        var dispatcher = new DispatcherService();
        var e1 = new ElevatorCar(1);
        var e2 = new ElevatorCar(2);
        e1.AssignTarget(8); // busy

        var selected = dispatcher.SelectElevator(new[] { e1, e2 }, 5);

        Assert.Equal(2, selected.Id);
    }

    [Fact]
    public void Prefers_Lower_Id_When_Equidistant()
    {
        var dispatcher = new DispatcherService();
        var e1 = new ElevatorCar(1);
        var e2 = new ElevatorCar(2);
        // Set both at equal distance from target
        typeof(ElevatorCar).GetProperty("CurrentFloor").SetValue(e1, 4);
        typeof(ElevatorCar).GetProperty("CurrentFloor").SetValue(e2, 6);

        var selected = dispatcher.SelectElevator(new[] { e1, e2 }, 5);

        Assert.Equal(1, selected.Id);
    }
}
