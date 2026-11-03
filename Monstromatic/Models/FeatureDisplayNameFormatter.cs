using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Monstromatic.Models;

public static class FeatureDisplayNameFormatter
{
    public static string Format(
        MonsterFeature feature,
        IEnumerable<SkillDefinition> skillDefinitions)
    {
        var (title, details) = FormatParts(feature, skillDefinitions);
        return details.Length == 0 ? title : $"{title} {details}";
    }

    public static (string Title, string Details) FormatParts(
        MonsterFeature feature,
        IEnumerable<SkillDefinition> skillDefinitions)
    {
        if (!feature.Key.StartsWith("User_", StringComparison.Ordinal))
        {
            // Older catalogues include bracketed notes and modifiers in the name itself.
            var label = feature.DisplayName ?? string.Empty;
            var separator = label.IndexOf(" [", StringComparison.Ordinal);
            return separator > 0 ? (label[..separator], label[(separator + 1)..]) : (label, string.Empty);
        }

        var skillNames = skillDefinitions.ToDictionary(skill => skill.Tag, skill => skill.Name);
        var name = string.IsNullOrWhiteSpace(feature.DetailsDisplayName)
            ? feature.DisplayName
            : feature.DetailsDisplayName;
        var modifiers = new List<string>();

        if (feature.LevelModifier != 0)
        {
            modifiers.Add($"Ур {feature.LevelModifier:+0;-0}");
        }

        modifiers.AddRange(feature.GetSkillModifiers().Select(modifier =>
        {
            var skillName = skillNames.GetValueOrDefault(modifier.Tag, modifier.Tag);
            var value = modifier.Modifier.ToString("0.##", CultureInfo.CurrentCulture);
            return $"{skillName} ×{value}";
        }));

        return (name, string.Join(" + ", modifiers));
    }
}
