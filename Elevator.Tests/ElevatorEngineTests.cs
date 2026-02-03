using Elevator.Application.Services;
using Elevator.Application.Models;
using Xunit;

public class ElevatorEngineTests
{
    [Fact]
    public void Processes_Queued_Request()
    {
        var engine = new ElevatorEngine();

        engine.Enqueue(new ElevatorRequest(null, 5));
        engine.Tick(); // assignment happens here

        Assert.Contains(engine.Cars, e => !e.IsIdle);
    }

    [Fact]
    public void Does_Not_Assign_When_All_Elevators_Busy()
    {
        var engine = new ElevatorEngine();
        foreach (var car in engine.Cars)
            car.AssignTarget(2); // make all busy

        engine.Enqueue(new ElevatorRequest(null, 5));
        engine.Tick();

        Assert.All(engine.Cars, e => Assert.NotEqual(5, e.TargetFloor));
    }

    [Fact]
    public void Processes_Multiple_Queued_Requests()
    {
        var engine = new ElevatorEngine();
        engine.Enqueue(new ElevatorRequest(null, 3));
        engine.Enqueue(new ElevatorRequest(null, 7));
        engine.Tick();
        engine.Tick();

        Assert.Contains(engine.Cars, e => e.TargetFloor == 3);
        Assert.Contains(engine.Cars, e => e.TargetFloor == 7);
    }

    [Fact]
    public void Elevator_Reaches_Target_After_Ticks()
    {
        var engine = new ElevatorEngine();
        engine.Enqueue(new ElevatorRequest(null, 8));
        engine.Tick(); // assign
        for (int i = 0; i < 2; i++) engine.Tick(); // move

        Assert.Contains(engine.Cars, e => e.CurrentFloor == 8 && e.IsIdle);
    }

    [Fact]
    public void LastAssignedElevatorId_Is_Set_After_Assignment()
    {
        var engine = new ElevatorEngine();
        engine.Enqueue(new ElevatorRequest(null, 4));
        engine.Tick();

        Assert.NotNull(engine.LastAssignedElevatorId);
    }
}
