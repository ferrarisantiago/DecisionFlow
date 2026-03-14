namespace DecisionFlow.Api.Auth;

public static class ApplicationRoles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Contributor = "Contributor";
    public const string Viewer = "Viewer";

    public static readonly string[] All = [Admin, Manager, Contributor, Viewer];
}
