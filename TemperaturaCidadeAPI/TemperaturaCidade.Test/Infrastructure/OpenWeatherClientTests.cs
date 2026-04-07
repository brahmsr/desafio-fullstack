using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using RichardSzalay.MockHttp;
using TemperaturaCidade.Infrastructure.External;

namespace TemperaturaCidade.Tests.Infrastructure
{
    [TestFixture]
    public class OpenWeatherClientTests
    {
        private const string BaseUrl = "https://api.openweathermap.org/data/2.5/";
        private const string FakeApiKey = "test-key";

        // MockHttp.ToHttpClient() não aceita parâmetros — o BaseAddress é setado no HttpClient
        private static HttpClient CreateClient(MockHttpMessageHandler mockHttp)
        {
            var client = mockHttp.ToHttpClient();
            client.BaseAddress = new Uri(BaseUrl);
            return client;
        }

        [Test]
        public async Task GetByCityAsync_ValidCity_ReturnsNameAndTemperature()
        {
            // Arrange
            var mockHttp = new MockHttpMessageHandler();
            mockHttp.When($"{BaseUrl}weather*")
                    .Respond(HttpStatusCode.OK, JsonContent.Create(
                        new { name = "São Paulo", main = new { temp = 28.5 } }));

            var client = new OpenWeatherClient(CreateClient(mockHttp));

            // Act
            var result = await client.GetByCityAsync("São Paulo", FakeApiKey);

            // Assert
            result.Name.Should().Be("São Paulo");
            result.Main.Temp.Should().Be(28.5m);
        }

        [Test]
        public async Task GetByCoordinatesAsync_ValidCoords_ReturnsTemperature()
        {
            // Arrange
            var mockHttp = new MockHttpMessageHandler();
            mockHttp.When($"{BaseUrl}weather*")
                    .Respond(HttpStatusCode.OK, JsonContent.Create(
                        new { name = "Campinas", main = new { temp = 22.0 } }));

            var client = new OpenWeatherClient(CreateClient(mockHttp));

            // Act
            var result = await client.GetByCoordinatesAsync(-22.9, -47.06, FakeApiKey);

            // Assert
            result.Main.Temp.Should().Be(22.0m);
        }

        [Test]
        public void GetByCityAsync_ApiReturns401_ThrowsHttpRequestException()
        {
            // Arrange
            var mockHttp = new MockHttpMessageHandler();
            mockHttp.When($"{BaseUrl}weather*")
                    .Respond(HttpStatusCode.Unauthorized);

            var client = new OpenWeatherClient(CreateClient(mockHttp));

            // Act
            var act = async () => await client.GetByCityAsync("QualquerCidade", FakeApiKey);

            // Assert
            act.Should().ThrowAsync<HttpRequestException>();
        }
    }
}
