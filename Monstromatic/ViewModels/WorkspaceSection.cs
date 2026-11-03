using System.Collections.Generic;

namespace Monstromatic.ViewModels;

public sealed record WorkspaceSection(string Key, string Title, IReadOnlyCollection<FeatureViewModel> Features)
{
    public const string ManualKey = "manual";
    public const string BestiaryKey = "bestiary";
    public const string LevelKey = "level";

    public bool IsManual => Key == ManualKey;
    public bool IsBestiary => Key == BestiaryKey;
    public bool IsFilter => !IsManual && !IsBestiary;
    public bool StartsFilters => Key == LevelKey;
    public int FeatureCount => Features.Count;
    public string FeatureHeading => IsManual ? "Все особенности" : Title;
}
