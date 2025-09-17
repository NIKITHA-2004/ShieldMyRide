using System;

namespace ShieldMyRide.Services
{
    public interface IPremiumCalculator
    {
        decimal Calculate(string vehicleType, int userAge, string coverageType, string addons, out string breakdown);
    }

    public class PremiumCalculator : IPremiumCalculator
    {
        public decimal Calculate(string vehicleType, int userAge, string coverageType, string addons, out string breakdown)
        {
            decimal basePremium = 5000m; // base amount
            decimal vehicleFactor = vehicleType.ToLower() switch
            {
                "car" => 1.2m,
                "bike" => 0.8m,
                _ => 1.0m
            };

            decimal ageFactor = userAge < 25 ? 1.5m : 1.0m;
            decimal coverageFactor = coverageType.ToLower() == "comprehensive" ? 2.0m : 1.0m;

            decimal addonsCost = 0m;
            if (!string.IsNullOrEmpty(addons))
            {
                foreach (var addon in addons.Split(','))
                {
                    if (addon.Trim().ToLower() == "roadside") addonsCost += 500;
                    if (addon.Trim().ToLower() == "zero-depreciation") addonsCost += 1500;
                }
            }

            decimal premium = basePremium * vehicleFactor * ageFactor * coverageFactor + addonsCost;

            breakdown = $"Base: {basePremium}, VehicleFactor: {vehicleFactor}, AgeFactor: {ageFactor}, CoverageFactor: {coverageFactor}, AddonsCost: {addonsCost}";
            return premium;
        }
    }
}
