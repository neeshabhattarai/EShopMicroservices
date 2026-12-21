namespace Ordering.Domain.Entity;

public class OrderItem
{
    public Guid Id { get; private set; }

    public Guid ProductId { get; private set; }

    public string ProductName { get; private set; } = default!;

    public int Quantity { get; private set; }
    
    public decimal Price { get; private set; }

    public decimal SubTotal => Price * Quantity;

    public OrderItem(Guid productId, string productName, int quantity, decimal price)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("productId cannot be empty");
        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("Product Name cannot be empty");
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price));
        this.Id = Guid.NewGuid();
        this.ProductId = productId;
        this.ProductName = productName;
        this.Quantity = quantity;
        this.Price = price;
    }
    public void UpdateQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));
        this.Quantity = quantity;
    }
}
