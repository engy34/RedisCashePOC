using RedisCashePOC.Domain.Exceptions;

namespace RedisCashePOC.Domain.Entities
{
    public sealed class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }
        private Product() { }


        public static Product Create(int id, string name, decimal price, int stock)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Product name cannot be empty.");

            if (price < 0)
                throw new DomainException("Product price cannot be negative.");

            if (stock < 0)
                throw new DomainException("Stock cannot be negative.");

            return new Product
            {
                Id = id,
                Name = name,
                Price = price,
                Stock = stock,
                CreatedAt = DateTime.UtcNow
            };
        }


        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice < 0)
                throw new DomainException("Price cannot be negative.");

            Price = newPrice;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ReduceStock(int quantity)
        {
            if (quantity > Stock)
                throw new DomainException($"Insufficient stock. Available: {Stock}, Requested: {quantity}.");

            Stock -= quantity;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
