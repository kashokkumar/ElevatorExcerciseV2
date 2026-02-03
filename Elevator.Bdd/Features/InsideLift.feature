Feature: Inside lift destination selection

  Scenario: Passenger selects a destination inside the lift
    Given elevator 1 is idle at floor 3
    When passenger selects floor 8 inside the lift
    Then elevator 1 should move towards floor 8
