using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.ApplicationInsights;

namespace BPCalculator.Pages
{
    public class BloodPressureModel : PageModel
    {
        private readonly TelemetryClient _telemetryClient;

        public BloodPressureModel(TelemetryClient telemetryClient)
        {
            _telemetryClient = telemetryClient;
        }

        [BindProperty]
        public BloodPressure BP { get; set; }

        // Setup initial data
        public void OnGet()
        {
            BP = new BloodPressure()
            {
                Systolic = 100,
                Diastolic = 60
            };
        }

        // POST, validate
        public IActionResult OnPost()
        {
            // Extra validation
            if (!(BP.Systolic > BP.Diastolic))
            {
                ModelState.AddModelError("",
                    "Systolic must be greater than Diastolic");
            }

            // Application Insights telemetry
            if (ModelState.IsValid)
            {
                _telemetryClient.TrackEvent("CalculationSuccessful");
            }
            else
            {
                _telemetryClient.TrackEvent("InvalidSubmission");
            }

            return Page();
        }
    }
}