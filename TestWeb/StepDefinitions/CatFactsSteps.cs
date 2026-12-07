using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Reqnroll;
using RestSharp;

namespace TestWeb.StepDefinitions
{
    [Binding]
    public class CatFactsSteps
    {
        private RestClient _client;
        private RestResponse _response;

        [Given(@"I use the Cat Facts API")]
        public void GivenIUseTheCatFactsApi()
        {
            _client = new RestClient("https://catfact.ninja");
        }

        [When(@"I send a GET request to ""(.*)""")]
        public void WhenISendAGetRequestTo(string endpoint)
        {
            var request = new RestRequest(endpoint, Method.Get);
            _response = _client.Execute(request);
        }

        [Then(@"the API response status code should be (.*)")]
        public void ThenTheApiResponseStatusCodeShouldBe(int statusCode)
        {
            Assert.That((int)_response.StatusCode, Is.EqualTo(statusCode));
        }

        [Then(@"the response should contain a non-empty ""(.*)"" field")]
        public void ThenTheResponseShouldContainANonEmptyField(string fieldName)
        {
            var json = JObject.Parse(_response.Content);
            var value = json[fieldName]?.ToString();
            Assert.That(value, Is.Not.Null.And.Not.Empty);
        }
    }
}