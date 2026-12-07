Feature: Public Cat Facts API testing

Scenario: Get a random cat fact
	Given I use the Cat Facts API
	When I send a GET request to "/fact"
	Then the API response status code should be 200
	And the response should contain a non-empty "fact" field

Scenario: Request a non-existent endpoint
	Given I use the Cat Facts API
	When I send a GET request to "/invalid_endpoint"
	Then the API response status code should be 404