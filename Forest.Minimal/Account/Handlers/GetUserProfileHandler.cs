using Forest.Minimal.Common.Handlers;

namespace Forest.Minimal.Account.Handlers;

public sealed class GetUserProfileHandler(ForestContext context) : IHandler<EntityId, ProfileResult>
{
    public async Task<Result<ProfileResult>> HandlerAsync(EntityId request, CancellationToken token)
    {
        var user = await (
            from x in context.Users
            where x.Key == request
            select new ProfileResult(x.Security.Email, x.UserName, x.Details!.FirstName, x.Details!.LastName, x.Details!.PhotoId, x.Details!.BannerId, x.Security.Role.ToString())
            ).FirstOrDefaultAsync(token);

        return user is null ? Result.NotFound() : Result.Success(user);
    }
}