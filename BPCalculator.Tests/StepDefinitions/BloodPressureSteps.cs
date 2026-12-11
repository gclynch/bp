using Reqnroll;
using Xunit;

namespace BPCalculator.Tests.StepDefinitions
{
    [Binding]
    public class BloodPressureSteps
    {
        private readonly BloodPressure _bp = new BloodPressure();
        private BPCategory _category;

        [Given(@"a systolic reading of (.*)")]
        public void GivenSystolicReading(int systolic)
        {
            _bp.Systolic = systolic;
        }

        [Given(@"a diastolic reading of (.*)")]
        public void GivenDiastolicReading(int diastolic)
        {
            _bp.Diastolic = diastolic;
        }

        [When(@"the blood pressure is calculated")]
        public void WhenBloodPressureIsCalculated()
        {
            _category = _bp.Category;
        }

        [Then(@"the category should be (.*)")]
        public void ThenCategoryShouldBe(string category)
        {
            Assert.Equal(category, _category.ToString());
        }
    }
}