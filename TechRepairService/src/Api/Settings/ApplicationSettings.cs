namespace Api.Settings;

public class ApplicationSettings
{
    public const string SectionName = "ApplicationSettings";
    public string ServiceName { get; init; } = "TechRepairService API";
    public string SupportEmail { get; init; } = "admin@techrepair.local";
}