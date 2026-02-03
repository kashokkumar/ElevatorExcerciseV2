
# Elevator Control System (Production-style Demo)

## What this demonstrates
- Dispatcher-based elevator assignment
- Parallel request handling using ConcurrentQueue
- Deterministic simulation loop
- Clean Architecture layering
- Unit testing + BDD (Reqnroll)
- Environment-based configuration

## Architecture
Domain -> Application -> Infrastructure -> Web

## Run
dotnet run --project Elevator.Web

## Test
dotnet test

## Config
Timing is configured per environment using appsettings.
