
using Elevator.Domain.Enums;

namespace Elevator.Domain.Entities;

public class ElevatorCar
{
    public int Id { get; }
    public int CurrentFloor { get; private set; } = 10;
    public Direction Direction { get; private set; } = Direction.Idle;
    public int? TargetFloor { get; private set; }

    public bool IsIdle => TargetFloor == null;

    public ElevatorCar(int id) => Id = id;

    public bool IsCommitted { get; private set; }

    public bool JustAssigned { get; private set; }

    public void AssignTarget(int floor)
    {
        TargetFloor = floor;
        IsCommitted = true;
        JustAssigned = true;

        Direction = floor > CurrentFloor ? Direction.Up :
                    floor < CurrentFloor ? Direction.Down :
                    Direction.Idle;
    }



    public void Step()
    {
        if (TargetFloor == null)
            return;

        // Do not move on the same tick as assignment
        if (JustAssigned)
        {
            JustAssigned = false;
            return;
        }

        CurrentFloor += Direction == Direction.Up ? 1 : -1;

        if (CurrentFloor == TargetFloor)
        {
            TargetFloor = null;
            Direction = Direction.Idle;
            IsCommitted = false;
        }
    }

}
