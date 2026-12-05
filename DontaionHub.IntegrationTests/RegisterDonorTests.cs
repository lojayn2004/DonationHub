using static RestAssured.Dsl;
using System.Net;
using System.Net.Http.Json;

namespace DontaionHub.IntegrationTests
{

    [Collection("Api")]
    public class RegisterDonorTests
{ 
    private readonly KestrelWebApplicationFactory _factory;

    public RegisterDonorTests(KestrelWebApplicationFactory factory)
    {
        _factory = factory;
        _ = factory.CreateClient();   
    }

    
        [Fact]
        public void RegisterUser_WithValidData_ReturnsSuccess()
        {
            var registerDonorPayload = new
            {
                 email = "lojaynk@gmail.com",
                 password =  "Strong@Password!123",
                 fullName =  "Lojayn Khaled",
                 userName = "LojaynKhaled",
                 preferredLanguage =  "en"

            };
            Given()
                .ContentType("application/json")
                .Body(registerDonorPayload)
           .When()
                .Post($"{_factory.BaseUrl}/api/v1/auth/register")
           .Then()
                .StatusCode(200);


        }

        [Theory]
        [InlineData("ar", "اللغة المفضلة")]
        [InlineData("en", "Preferred language")]
        [InlineData("fr", "Preferred language")]
        [InlineData(null, "Preferred language")]
        public async Task InvalidPreferredLanguage_ReturnsMessageForRequestCulture(
            string? culture,
            string expectedMessage)
        {
            using var client = new HttpClient { BaseAddress = new Uri(_factory.BaseUrl) };
            using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/register")
            {
                Content = JsonContent.Create(new
                {
                    email = "localization-test@example.com",
                    password = "Strong@Password!123",
                    fullName = "Localization Test",
                    userName = "localization-test",
                    preferredLanguage = "fr"
                })
            };

            if (culture is not null)
                request.Headers.AcceptLanguage.ParseAdd(culture);

            using var response = await client.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Contains(expectedMessage, body, StringComparison.Ordinal);
        }
    }
}
