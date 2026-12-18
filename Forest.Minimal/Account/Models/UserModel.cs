using Forest.Minimal.Common.Models;
using Forest.Minimal.Payment.Models;

namespace Forest.Minimal.Account.Models;

public sealed class UserModel : EntityBase, IAccount
{
    public required string UserName { get; set; }
    public Details? Details { get; set; }
    public required Security Security { get; init; }
    public ICollection<TokenModel> Tokens { get; set; } = new HashSet<TokenModel>();
    public ICollection<Purchase> Purchases { get; set; } = new HashSet<Purchase>();
    public ICollection<Payments> Payments { get; set; } = new HashSet<Payments>();
}