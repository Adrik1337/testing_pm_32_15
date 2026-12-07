using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Reqnroll;
using RestSharp;
using System.Net;

namespace TestWeb.StepDefinitions
{
    [Binding]
    public class BookingSteps
    {
        private readonly RestClient _client = new RestClient("https://restful-booker.herokuapp.com");
        private RestResponse _response;
        private string _token;
        private int _bookingId;

        [Given(@"I am authenticated as admin")]
        public void GivenIAmAuthenticatedAsAdmin()
        {
            var request = new RestRequest("/auth", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(new { username = "admin", password = "password123" });

            _response = _client.Execute(request);
            Assert.That(_response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var json = JObject.Parse(_response.Content);
            _token = json["token"]?.ToString();
            Assert.That(_token, Is.Not.Null.And.Not.Empty);
        }

        [When(@"I create a new booking with firstname ""(.*)"" and lastname ""(.*)""")]
        public void WhenICreateANewBooking(string firstname, string lastname)
        {
            var request = new RestRequest("/booking", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(new
            {
                firstname = firstname,
                lastname = lastname,
                totalprice = 150,
                depositpaid = true,
                bookingdates = new { checkin = "2026-05-01", checkout = "2026-05-05" },
                additionalneeds = "Breakfast"
            });

            _response = _client.Execute(request);
        }

        [Then(@"the response status code should be (.*)")]
        public void ThenTheResponseStatusCodeShouldBe(int statusCode)
        {
            Assert.That((int)_response.StatusCode, Is.EqualTo(statusCode));
        }

        [Then(@"the booking should be saved with a valid ID")]
        public void ThenTheBookingShouldBeSavedWithAValidID()
        {
            var json = JObject.Parse(_response.Content);
            _bookingId = json["bookingid"]?.Value<int>() ?? 0;
            Assert.That(_bookingId, Is.GreaterThan(0));
        }

        [When(@"I retrieve the created booking by ID")]
        public void WhenIRetrieveTheCreatedBookingByID()
        {
            var request = new RestRequest($"/booking/{_bookingId}", Method.Get);
            request.AddHeader("Accept", "application/json");
            _response = _client.Execute(request);
        }

        [Then(@"the retrieved booking should have firstname ""(.*)"" and lastname ""(.*)""")]
        public void ThenTheRetrievedBookingShouldHaveFirstnameAndLastname(string firstname, string lastname)
        {
            var json = JObject.Parse(_response.Content);
            Assert.That(json["firstname"]?.ToString(), Is.EqualTo(firstname));
            Assert.That(json["lastname"]?.ToString(), Is.EqualTo(lastname));
        }

        [When(@"I update the booking firstname to ""(.*)""")]
        public void WhenIUpdateTheBookingFirstnameTo(string newFirstname)
        {
            var request = new RestRequest($"/booking/{_bookingId}", Method.Put);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Cookie", $"token={_token}");
            request.AddJsonBody(new
            {
                firstname = newFirstname,
                lastname = "Petrenko",
                totalprice = 150,
                depositpaid = true,
                bookingdates = new { checkin = "2026-05-01", checkout = "2026-05-05" },
                additionalneeds = "Breakfast"
            });

            _response = _client.Execute(request);
        }

        [Then(@"the updated booking should have firstname ""(.*)""")]
        public void ThenTheUpdatedBookingShouldHaveFirstname(string expectedFirstname)
        {
            var json = JObject.Parse(_response.Content);
            Assert.That(json["firstname"]?.ToString(), Is.EqualTo(expectedFirstname));
        }

        [When(@"I delete the booking")]
        public void WhenIDeleteTheBooking()
        {
            var request = new RestRequest($"/booking/{_bookingId}", Method.Delete);
            request.AddHeader("Cookie", $"token={_token}");
            _response = _client.Execute(request);
        }
    }
}