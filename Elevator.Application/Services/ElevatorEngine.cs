
using System.Collections.Concurrent;
using Elevator.Domain.Entities;
using Elevator.Application.Models;

namespace Elevator.Application.Services;

public class ElevatorEngine
{
    private readonly ConcurrentQueue<ElevatorRequest> _queue = new();
    private readonly List<ElevatorCar> _cars =
        Enumerable.Range(1,4).Select(i => new ElevatorCar(i)).ToList();

    private readonly DispatcherService _dispatcher = new();

    public int? LastAssignedElevatorId { get; private set; }

    public IReadOnlyList<ElevatorCar> Cars => _cars;

    public void Enqueue(ElevatorRequest request) => _queue.Enqueue(request);

    public void Tick()
    {
        LastAssignedElevatorId = null;

        if (_queue.TryDequeue(out var req))
        {
            var car = req.ElevatorId.HasValue
                ? _cars.First(c => c.Id == req.ElevatorId)
                : _dispatcher.SelectElevator(_cars, req.Floor);

            if (car.IsIdle)
            {
                car.AssignTarget(req.Floor);
                LastAssignedElevatorId = car.Id;
            }
        }

        foreach (var car in _cars)
            car.Step();
    }

}
