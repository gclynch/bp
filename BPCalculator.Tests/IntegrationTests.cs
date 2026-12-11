using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BPCalculator.Tests
{
    public class IntegrationTests :
        IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public IntegrationTests(
            WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Theory]
        [InlineData("/")]
        [InlineData("/Privacy")]
        [InlineData("/Error")]
        public async Task Pages_ReturnSuccessfulResponse(string url)
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync(url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task HomePage_ContainsCalculator()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/");
            var content = await response.Content.ReadAsStringAsync();

            Assert.Contains("BP Category Calculator", content);
            Assert.Contains("Systolic", content);
            Assert.Contains("Diastolic", content);
        }

        [Fact]
        public async Task HomePage_ContainsPressureScale()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/");
            var content = await response.Content.ReadAsStringAsync();

            Assert.Contains("Blood Pressure Scale", content);
            Assert.Contains("systolic-marker", content);
            Assert.Contains("diastolic-marker", content);
        }

        [Fact]
        public async Task HomePage_DisplaysDefaultReading()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/");
            var content = await response.Content.ReadAsStringAsync();

            Assert.Contains("100/60 mmHg", content);
            Assert.Contains("Ideal Blood Pressure", content);
        }
    }
}