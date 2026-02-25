namespace DevCode;

public class Product
{
    public string SKU { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public Product(string sku, string name, decimal price, int quantity) : this()
    {
        SKU = sku;
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public Product()
    {
    }
}
