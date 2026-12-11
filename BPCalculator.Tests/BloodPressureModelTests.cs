using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BPCalculator.Pages;
using Xunit;

namespace BPCalculator.Tests
{
    public class BloodPressureModelTests
    {
        private BloodPressureModel CreateModel()
        {
            var configuration = new TelemetryConfiguration
            {
                DisableTelemetry = true
            };

            return new BloodPressureModel(
                new TelemetryClient(configuration));
        }

        [Fact]
        public void OnGet_SetsDefaultBloodPressure()
        {
            var model = CreateModel();

            model.OnGet();

            Assert.Equal(100, model.BP.Systolic);
            Assert.Equal(60, model.BP.Diastolic);
        }

        [Theory]
        [InlineData(100, 60)]
        [InlineData(120, 80)]
        [InlineData(150, 95)]
        public void OnPost_ValidReading_ReturnsPage(
            int systolic, int diastolic)
        {
            var model = CreateModel();

            model.BP = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = diastolic
            };

            var result = model.OnPost();

            Assert.True(model.ModelState.IsValid);
            Assert.IsType<PageResult>(result);
        }

        [Theory]
        [InlineData(80, 90)]
        [InlineData(90, 90)]
        [InlineData(70, 100)]
        public void OnPost_InvalidPressureOrder_ReturnsError(
            int systolic, int diastolic)
        {
            var model = CreateModel();

            model.BP = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = diastolic
            };

            var result = model.OnPost();

            Assert.False(model.ModelState.IsValid);
            Assert.IsType<PageResult>(result);
        }

        [Fact]
        public void OnPost_ExistingValidationError_RemainsInvalid()
        {
            var model = CreateModel();

            model.BP = new BloodPressure
            {
                Systolic = 191,
                Diastolic = 80
            };

            model.ModelState.AddModelError(
                "BP.Systolic", "Invalid Systolic Value");

            model.OnPost();

            Assert.False(model.ModelState.IsValid);
        }
    }
}