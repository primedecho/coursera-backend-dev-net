namespace UserManagementAPI.Configuration;

public sealed class ApiAuthOptions
{
    public const string SectionName = "ApiAuth";

    public string ApiToken { get; set; } = string.Empty;
}