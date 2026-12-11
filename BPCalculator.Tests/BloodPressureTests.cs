using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BPCalculator;
using Xunit;

namespace BPCalculator.Tests
{
    public class BloodPressureTests
    {
        // Test blood pressure categories and boundaries
        [Theory]
        [InlineData(70, 40, BPCategory.Low)]
        [InlineData(80, 50, BPCategory.Low)]
        [InlineData(89, 59, BPCategory.Low)]
        [InlineData(90, 59, BPCategory.Ideal)]
        [InlineData(89, 60, BPCategory.Ideal)]
        [InlineData(100, 60, BPCategory.Ideal)]
        [InlineData(119, 79, BPCategory.Ideal)]
        [InlineData(120, 75, BPCategory.PreHigh)]
        [InlineData(110, 80, BPCategory.PreHigh)]
        [InlineData(125, 85, BPCategory.PreHigh)]
        [InlineData(139, 89, BPCategory.PreHigh)]
        [InlineData(140, 70, BPCategory.High)]
        [InlineData(130, 90, BPCategory.High)]
        [InlineData(150, 95, BPCategory.High)]
        [InlineData(190, 100, BPCategory.High)]
        public void Category_ReturnsExpectedResult(
            int systolic, int diastolic, BPCategory expected)
        {
            var bp = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = diastolic
            };

            Assert.Equal(expected, bp.Category);
        }

        // Test input range validation
        [Theory]
        [InlineData(69, 50, false)]
        [InlineData(191, 80, false)]
        [InlineData(100, 39, false)]
        [InlineData(150, 101, false)]
        [InlineData(70, 40, true)]
        [InlineData(190, 100, true)]
        [InlineData(120, 80, true)]
        public void InputRanges_ReturnExpectedValidation(
            int systolic, int diastolic, bool expected)
        {
            var bp = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = diastolic
            };

            var context = new ValidationContext(bp);
            var results = new List<ValidationResult>();

            bool valid = Validator.TryValidateObject(
                bp, context, results, true);

            Assert.Equal(expected, valid);
        }

        // Test systolic chart marker positions
        [Theory]
        [InlineData(70, 20)]
        [InlineData(100, 40)]
        [InlineData(115, 50)]
        [InlineData(160, 80)]
        [InlineData(190, 100)]
        public void SystolicChart_ReturnsCorrectPosition(
            int systolic, double expected)
        {
            var bp = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = 40
            };

            Assert.Equal(expected, bp.SystolicChart, 6);
        }

        // Test diastolic chart marker positions
        [Theory]
        [InlineData(40, 0)]
        [InlineData(55, 10)]
        [InlineData(70, 20)]
        [InlineData(85, 30)]
        [InlineData(100, 40)]
        public void DiastolicChart_ReturnsCorrectPosition(
            int diastolic, double expected)
        {
            var bp = new BloodPressure
            {
                Systolic = 150,
                Diastolic = diastolic
            };

            Assert.Equal(expected, bp.DiastolicChart, 6);
        }
    }
}