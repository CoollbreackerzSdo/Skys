namespace Forest.Minimal.Payment.Models;

public sealed class Product : EntityBase, IProduct
{
    public required decimal Price { get; set; }
    //no coloque movieId porque y si s quiere usar otra cosa como producto que no sea un typo película
    public required EntityId ElementId { get; init; }
    public required ProductState State { get; set; }
    public string Currency { get; init; } = "usd";
    public string? ProviderProductId { get; set; }
    public string? ProviderPriceId { get; set; }
}
