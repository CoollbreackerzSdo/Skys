namespace Forest.Minimal.Payment.Models;

public interface IProduct
{
    EntityId ElementId { get; }
    decimal Price { get; }
    ProductState State { get; }
}
