namespace AspNetMedicalSuppliesWeek1.Api.Models;

public class MedicalSupply
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Brand { get; set; } = "";
    public int ImportYear { get; set; }
    public int Quantity { get; set; }
}