namespace Forest.Minimal.Payment.Models;

//esta tabla es solo para especificar la lista de producto que el usuario tiene en el carrito(es immutable porque no se deshabilita si no que se borra puesto que guardar datos de un carro y usar IEnable llenaría la base de datos de datos inútiles)
public sealed record ProductsPurchase(EntityId PurchaseId, EntityId ProductId) : IEntity<EntityId>
{
    public EntityId Key { get; init; } = Guid.CreateVersion7();
}
