namespace Forest.Shared.Models.Auth;

public sealed record ProfileResult(string Email, string UserName, string? FirstName, string? LastName, string? PhotoId, string? BannerId, string Role);