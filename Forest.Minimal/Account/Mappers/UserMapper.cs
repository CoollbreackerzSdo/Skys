using Forest.Minimal.Account.Handlers;
using Forest.Minimal.Account.Models;
using Riok.Mapperly.Abstractions;

namespace Forest.Minimal.Account.Mappers;

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true, EnabledConversions = MappingConversionType.All)]
public static partial class UserMapper
{
    [MapPropertyFromSource(nameof(UserModel.Security), Use = nameof(ToSecurity))]
    [MapPropertyFromSource(nameof(UserModel.Details), Use = nameof(ToDetails))]
    [MapperIgnoreTarget(nameof(UserModel.Key))]
    [MapperIgnoreTarget(nameof(UserModel.Tokens))]
    [MapperIgnoreTarget(nameof(UserModel.IsEnable))]
    [MapperIgnoreTarget(nameof(UserModel.Register))]
    public static partial UserModel ToUserModel(SignUpCommand source);
    [MapperIgnoreSource(nameof(SignUpCommand.Banner))]
    [MapperIgnoreSource(nameof(SignUpCommand.Photo))]
    [MapperIgnoreSource(nameof(SignUpCommand.UserName))]
    [MapperIgnoreSource(nameof(SignUpCommand.Email))]
    [MapperIgnoreSource(nameof(SignUpCommand.Password))]
    [MapperIgnoreTarget(nameof(Details.PhotoId))]
    [MapperIgnoreTarget(nameof(Details.BannerId))]
    public static partial Details ToDetails(SignUpCommand command);
    [MapperIgnoreSource(nameof(SignUpCommand.Banner))]
    [MapperIgnoreSource(nameof(SignUpCommand.Photo))]
    [MapperIgnoreSource(nameof(SignUpCommand.UserName))]
    [MapperIgnoreSource(nameof(SignUpCommand.FirstName))]
    [MapperIgnoreSource(nameof(SignUpCommand.LastName))]
    [MapperIgnoreTarget(nameof(Security.Role))]
    public static partial Security ToSecurity(SignUpCommand command);
    [MapperIgnoreSource(nameof(UserModel.Key))]
    [MapperIgnoreSource(nameof(UserModel.IsEnable))]
    [MapperIgnoreSource(nameof(UserModel.Tokens))]
    [MapperIgnoreSource(nameof(UserModel.Register))]
    [MapProperty(nameof(UserModel.UserName), nameof(ProfileResult.UserName))]
    [MapProperty(nameof(UserModel.Details.FirstName), nameof(ProfileResult.FirstName))]
    [MapProperty(nameof(UserModel.Details.LastName), nameof(ProfileResult.LastName))]
    [MapProperty(nameof(UserModel.Security.Email), nameof(ProfileResult.Email))]
    [MapProperty(nameof(UserModel.Details.PhotoId), nameof(ProfileResult.PhotoId))]
    [MapProperty(nameof(UserModel.Details.BannerId), nameof(ProfileResult.BannerId))]
    public static partial ProfileResult ToProfile(UserModel model);
}