namespace WeTalk.Infrastructure;

public sealed class DependencyOptions
{
    public const string SectionName = "Dependencies";

    public string MySql { get; init; } = string.Empty;
    public string Redis { get; init; } = string.Empty;
}
