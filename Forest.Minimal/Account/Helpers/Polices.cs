using Forest.Minimal.Account.Models;

namespace Forest.Minimal.Account.Helpers;

public static class Polices
{
    public const string Staff = "staff";
    public const string User = "user";
    public const string Admin = "admin";
    public static bool ValidateRole(string? value, params Roles[] validRoles) 
        => Enum.TryParse<Roles>(value, out var role) && validRoles.Contains(role);
}