namespace Dockweave.Domain.Constants;

public static class AppPermissions
{
    public const string ClaimType = "permission";

    public const string ProfileView = "Profile.View";
    public const string ProfileUpdate = "Profile.Update";
    public const string UsersView = "Users.View";
    public const string UsersCreate = "Users.Create";
    public const string UsersUpdate = "Users.Update";
    public const string UsersDelete = "Users.Delete";
    public const string RolesView = "Roles.View";
    public const string RolesCreate = "Roles.Create";
    public const string RolesUpdate = "Roles.Update";
    public const string RolesDelete = "Roles.Delete";
    public const string LocationView = "Location.View";
    public const string LocationSearch = "Location.Search";
    public const string LocationRoute = "Location.Route";

    public static IReadOnlyList<string> All { get; } =
    [
        ProfileView, ProfileUpdate,
        UsersView, UsersCreate, UsersUpdate, UsersDelete,
        RolesView, RolesCreate, RolesUpdate, RolesDelete,
        LocationView, LocationSearch, LocationRoute
    ];

    public static IReadOnlyList<string> DefaultUser { get; } =
    [
        ProfileView, ProfileUpdate,
        LocationView, LocationSearch, LocationRoute
    ];
}
