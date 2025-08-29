namespace ProductInventoryManager.Models;

public class Product
{
    public int ProductID { get; set; }          // Dictionary key
    public string Name { get; set; } = "";
    public decimal Price { get; set; }          // ZAR
}
