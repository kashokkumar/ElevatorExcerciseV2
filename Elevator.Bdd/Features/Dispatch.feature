
Feature: Elevator dispatch

Scenario: Multiple hall calls are handled by different elevators
  Given all elevators are idle
  When hall calls are placed on floor 9, 8 and 7
  Then different elevators should be assigned

Scenario: Elevator continues in same direction while serving requests
  Given an elevator is at floor 5
  When destination floors 7 and 9 are selected
  Then the elevator should only move upwards

