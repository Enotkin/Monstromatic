using System.Collections.Generic;

namespace Monstromatic.ViewModels;

public sealed record FeatureCategory(string Key, string Title, IReadOnlyCollection<FeatureViewModel> Features)
{
    public const string AllKey = "all";
    public bool IsAll => Key == AllKey;
    public int FeatureCount => Features.Count;
    public string Heading => IsAll ? "Все особенности" : Title;
}
