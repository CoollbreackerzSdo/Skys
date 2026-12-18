using Forest.Minimal.Account.Models;

namespace Forest.Minimal.Account.Services.Session;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    EntityId? UserId { get; }
    Guid? TokenId { get; }
    string? Email { get; }
    string? UserName { get; }
    Roles? Role { get; }
}
