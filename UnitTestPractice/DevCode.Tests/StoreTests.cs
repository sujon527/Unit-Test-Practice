using DevCode;
using Xunit;

namespace DevCode.Tests;

public class StoreTests
{
    [Fact]
    public void AddProduct_NewProduct_ShouldAddToStore()
    {
        // Arrange
        var store = new Store("MyStore", "Location1");
        var product = new Product("SKU1", "Product1", 10.5m, 5);

        // Act
        store.AddProduct(product);

        // Assert
        Assert.Single(store.GetProducts());
        Assert.Equal(product, store.GetProduct("SKU1"));
    }

    [Fact]
    public void AddProduct_ExistingSKUSameName_ShouldIncreaseQuantity()
    {
        // Arrange
        var store = new Store("MyStore", "Location1");
        store.AddProduct(new Product("SKU1", "Product1", 10.5m, 5));
        var secondProduct = new Product("SKU1", "Product1", 10.5m, 10);

        // Act
        store.AddProduct(secondProduct);

        // Assert
        Assert.Single(store.GetProducts());
        Assert.Equal(15, store.GetProduct("SKU1").Quantity);
    }

    [Fact]
    public void AddProduct_ExistingSKUDifferentName_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var store = new Store("MyStore", "Location1");
        store.AddProduct(new Product("SKU1", "Product1", 10.5m, 5));
        var differentProduct = new Product("SKU1", "Product2", 10.5m, 10);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => store.AddProduct(differentProduct));
    }

    [Fact]
    public void AddProduct_InvalidQuantity_ShouldThrowArgumentException()
    {
        // Arrange
        var store = new Store("MyStore", "Location1");
        var product = new Product("SKU1", "Product1", 10.5m, 0);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => store.AddProduct(product));
    }

    [Fact]
    public void RemoveProduct_ExistingProduct_ShouldRemoveFromStore()
    {
        // Arrange
        var store = new Store("MyStore", "Location1");
        var product = new Product("SKU1", "Product1", 10.5m, 5);
        store.AddProduct(product);

        // Act
        store.RemoveProduct(product);

        // Assert
        Assert.Empty(store.GetProducts());
    }

    [Fact]
    public void GetTotalQuantity_ShouldReturnSumOfAllQuantities()
    {
        // Arrange
        var store = new Store("MyStore", "Location1");
        store.AddProduct(new Product("SKU1", "Product1", 10m, 5));
        store.AddProduct(new Product("SKU2", "Product2", 20m, 10));

        // Act
        var totalQuantity = store.GetTotalQuantity();

        // Assert
        Assert.Equal(15, totalQuantity);
    }
}
