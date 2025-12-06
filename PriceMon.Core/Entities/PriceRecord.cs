namespace PriceMon.Core.Entities;

public class PriceRecord
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int StoreId { get; set; }
    public Store? Store { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "EUR";
    public DateTime Timestamp { get; set; }
    public string? Url { get; set; }
}
