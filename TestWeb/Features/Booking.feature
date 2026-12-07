Feature: Booking API CRUD operations

Scenario: Full CRUD lifecycle for a booking
	Given I am authenticated as admin
	When I create a new booking with firstname "Ivan" and lastname "Petrenko"
	Then the response status code should be 200
	And the booking should be saved with a valid ID
	When I retrieve the created booking by ID
	Then the retrieved booking should have firstname "Ivan" and lastname "Petrenko"
	When I update the booking firstname to "Oleg"
	Then the response status code should be 200
	And the updated booking should have firstname "Oleg"
	When I delete the booking
	Then the response status code should be 201
	When I retrieve the created booking by ID
	Then the response status code should be 404