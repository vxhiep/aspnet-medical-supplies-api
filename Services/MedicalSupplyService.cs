using AspNetMedicalSuppliesWeek1.Api.Models;

namespace AspNetMedicalSuppliesWeek1.Api.Services;

public class MedicalSupplyService
{
    private readonly List<MedicalSupply> _supplies =
    [
        new MedicalSupply { Id = 1, Name = "Syringe 5ml", Category = "Injection", Brand = "MedCare", ImportYear = 2024, Quantity = 50 },
        new MedicalSupply { Id = 2, Name = "Medical Gloves", Category = "Protection", Brand = "SafeHand", ImportYear = 2024, Quantity = 2 },
        new MedicalSupply { Id = 3, Name = "Cotton Roll", Category = "Wound Care", Brand = "PureSoft", ImportYear = 2023, Quantity = 0 },
        new MedicalSupply { Id = 4, Name = "Face Mask", Category = "Protection", Brand = "HealthPlus", ImportYear = 2024, Quantity = 20 }
    ];

    public List<MedicalSupply> GetAll() => _supplies;

    public object GetStats()
    {
        var totalSupplies = _supplies.Count;
        var totalQuantity = _supplies.Sum(x => x.Quantity);
        var availableSupplies = _supplies.Count(x => x.Quantity > 0);

        return new
        {
            TotalSupplies = totalSupplies,
            TotalQuantity = totalQuantity,
            AvailableSupplies = availableSupplies
        };
    }

    public string GetStockStatus(int quantity)
    {
        if (quantity <= 0) return "Out of stock";
        if (quantity <= 5) return "Low stock";
        return "Available";
    }
}