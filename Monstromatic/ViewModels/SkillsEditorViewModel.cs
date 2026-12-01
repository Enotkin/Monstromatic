using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using Monstromatic.Models;
using ReactiveUI;

namespace Monstromatic.ViewModels;

/// <summary>
/// Редактор набора скиллов профиля. Слева собирается монстр-пример, который
/// пересчитывается на каждое изменение, справа правится сам набор.
/// </summary>
public class SkillsEditorViewModel : ViewModelBase
{
    private const int FallbackPreviewLevel = 2;

    private readonly IReadOnlyDictionary<string, int> _qualities;
    private readonly IReadOnlyCollection<MonsterFeature> _features;
    private readonly IReadOnlyDictionary<string, IReadOnlyCollection<string>> _featureUsage;
    private readonly IReadOnlyCollection<string> _originalTags;

    private readonly int _startingPreviewLevel;
    private readonly Dictionary<SkillDraftViewModel, Skill> _previewSkills = [];
    private PreviewCard? _previewCard;
    private string _previewMessage = string.Empty;

    public SkillsEditorViewModel(
        IEnumerable<SkillDefinition> skills,
        IReadOnlyDictionary<string, int> qualities,
        IEnumerable<MonsterFeature> features,
        IReadOnlyDictionary<string, IReadOnlyCollection<string>>? featureUsage = null,
        bool isWizardStep = false)
    {
        _qualities = qualities;
        _features = features.ToArray();
        _featureUsage = featureUsage ?? new Dictionary<string, IReadOnlyCollection<string>>();
        IsWizardStep = isWizardStep;

        var existingSkills = skills.ToArray();
        _originalTags = existingSkills
            .Select(skill => skill.Tag)
            .Where(tag => !string.IsNullOrWhiteSpace(tag))
            .ToArray();

        Skills = new ObservableCollection<SkillDraftViewModel>(
            existingSkills.Select(CreateDraft));

        _startingPreviewLevel = qualities.Values
            .Where(level => level is >= 2 and <= 200 && level % 2 == 0)
            .DefaultIfEmpty(FallbackPreviewLevel)
            .Min();

        AddSkillCommand = ReactiveCommand.Create(AddSkill);
        Refresh();
    }

    public ObservableCollection<SkillDraftViewModel> Skills { get; }

    public ReactiveCommand<Unit, Unit> AddSkillCommand { get; }

    /// <summary>
    /// Окно открыто как шаг мастера создания профиля.
    /// </summary>
    public bool IsWizardStep { get; }

    public string ConfirmButtonTooltip => IsWizardStep ? "Далее" : "Сохранить";

    public MonsterViewModel? PreviewMonster => _previewCard;

    public string PreviewMessage
    {
        get => _previewMessage;
        private set => this.RaiseAndSetIfChanged(ref _previewMessage, value);
    }

    public bool CanSave => Skills.Count > 0 && Skills.All(skill => skill.IsValid);

    public string ValidationMessage
    {
        get
        {
            if (Skills.Count == 0)
            {
                return "Добавьте хотя бы один скилл";
            }

            return CanSave ? string.Empty : "Исправьте отмеченные скиллы";
        }
    }

    /// <summary>
    /// Особенности, которые нельзя трогать: их уже используют монстры из
    /// бестиария. Пока они есть, удалить скилл нельзя — то же правило, что и
    /// при удалении особенности напрямую. null, если таких нет.
    /// </summary>
    public string? GetBlockedFeaturesMessage()
    {
        var blocked = GetDependentFeatures()
            .Select(feature => new { Feature = feature, Monsters = GetBestiaryUsage(feature) })
            .Where(usage => usage.Monsters.Count > 0)
            .ToArray();

        if (blocked.Length == 0)
        {
            return null;
        }

        return string.Join(
            Environment.NewLine,
            blocked.Select(usage =>
                $"• {usage.Feature.DisplayName} — {string.Join(", ", usage.Monsters.Select(name => $"«{name}»"))}"));
    }

    /// <summary>
    /// Текст предупреждения об особенностях, которые сломает удаление скиллов,
    /// или null, если удалять нечего.
    /// </summary>
    public string? GetFeatureRemovalWarning()
    {
        var removable = GetDependentFeatures()
            .Where(feature => GetBestiaryUsage(feature).Count == 0)
            .ToArray();

        if (removable.Length == 0)
        {
            return null;
        }

        return string.Join(
            Environment.NewLine,
            removable.Select(feature => $"• {feature.DisplayName}"));
    }

    private IReadOnlyCollection<MonsterFeature> GetDependentFeatures() =>
        SkillTagMigration.FindDependentFeatures(_features, GetRemovedTags());

    private IReadOnlyCollection<string> GetBestiaryUsage(MonsterFeature feature) =>
        _featureUsage.TryGetValue(feature.Key, out var monsters) ? monsters : [];

    public SkillsEditorResult CreateResult() =>
        new()
        {
            Skills = Skills.Select(skill => skill.CreateDefinition()).ToArray(),
            RenamedTags = GetRenamedTags(),
            RemovedTags = GetRemovedTags()
        };

    private IReadOnlyCollection<string> GetRemovedTags()
    {
        var survivingTags = Skills
            .Select(skill => skill.OriginalTag)
            .Where(tag => !string.IsNullOrWhiteSpace(tag))
            .ToHashSet(StringComparer.Ordinal);

        return _originalTags
            .Where(tag => !survivingTags.Contains(tag))
            .ToArray();
    }

    private IReadOnlyDictionary<string, string> GetRenamedTags() =>
        Skills
            .Where(skill => !string.IsNullOrWhiteSpace(skill.OriginalTag))
            .Where(skill => !string.Equals(skill.OriginalTag, skill.Tag.Trim(), StringComparison.Ordinal))
            .ToDictionary(skill => skill.OriginalTag, skill => skill.Tag.Trim(), StringComparer.Ordinal);

    private void AddSkill()
    {
        Skills.Add(CreateDraft(null));
        Refresh();
    }

    private SkillDraftViewModel CreateDraft(SkillDefinition? skill) =>
        new(skill, RemoveSkill, Refresh);

    private void RemoveSkill(SkillDraftViewModel skill)
    {
        Skills.Remove(skill);
        _previewSkills.Remove(skill);
        Refresh();
    }

    private void Refresh()
    {
        RefreshValidation();
        RebuildPreview(_previewCard?.Level ?? _startingPreviewLevel);
    }

    private void RefreshValidation()
    {
        var duplicateTags = Skills
            .Select(skill => skill.Tag.Trim())
            .Where(tag => !string.IsNullOrWhiteSpace(tag))
            .GroupBy(tag => tag, StringComparer.CurrentCultureIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToHashSet(StringComparer.CurrentCultureIgnoreCase);

        var number = 1;
        foreach (var skill in Skills)
        {
            skill.Number = number++;
            skill.IsDuplicateTag = duplicateTags.Contains(skill.Tag.Trim());
            skill.LevelValidationMessage = GetLevelValidationMessage(skill);
        }

        this.RaisePropertyChanged(nameof(CanSave));
        this.RaisePropertyChanged(nameof(ValidationMessage));
    }

    /// <summary>
    /// Базовый модификатор должен давать целую прибавку на каждом стартовом
    /// уровне — иначе расчёт навыка упадёт уже при генерации монстра.
    /// </summary>
    private string GetLevelValidationMessage(SkillDraftViewModel skill)
    {
        var modifier = decimal.ToDouble(skill.BaseModifier);
        var brokenQuality = _qualities
            .Where(quality => !Skill.IsModifierValidForLevel(quality.Value, modifier))
            .Select(quality => quality.Key)
            .FirstOrDefault();

        return brokenQuality is null
            ? string.Empty
            : $"Для типа «{brokenQuality}» этот модификатор даёт дробное значение";
    }

    private void RebuildPreview(int level)
    {
        var validSkills = Skills.Where(draft => draft.IsValid).ToArray();
        var visibleSkills = validSkills.Where(draft =>
            Skill.IsModifierValidForLevel(level, decimal.ToDouble(draft.BaseModifier))).ToArray();
        var definitions = visibleSkills.Select(draft => draft.CreateDefinition());
        var monster = new Monster(level, _previewCard?.Name ?? "Монстр", new FeaturesBundle([], definitions));

        // Ручная поправка привязана к строке редактора. Она переживает смену
        // тега или уровня, даже если строка временно скрылась из примера.
        foreach (var (draft, skill) in visibleSkills.Zip(monster.Skills))
        {
            if (_previewSkills.TryGetValue(draft, out var previous))
                skill.SetManualDelta(previous.ManualDelta);

            _previewSkills[draft] = skill;
        }

        _previewCard = new PreviewCard(monster, RebuildPreview, ResetPreview);
        this.RaisePropertyChanged(nameof(PreviewMonster));

        if (visibleSkills.Length < validSkills.Length)
            PreviewMessage = $"На уровне {level} скрыты скиллы, у которых получается дробное значение.";
        else if (Skills.Count == 0)
            PreviewMessage = "Добавьте скилл, чтобы увидеть его на карточке.";
        else if (visibleSkills.Length < Skills.Count)
            PreviewMessage = "Скиллы с ошибками появятся на карточке после исправления.";
        else
            PreviewMessage = string.Empty;
    }

    private void ResetPreview()
    {
        _previewSkills.Clear();
        RebuildPreview(_startingPreviewLevel);
    }

    private sealed class PreviewCard(Monster monster, Action<int> changeLevel, Action reset)
        : MonsterViewModel(monster)
    {
        protected override void SetLevel(int level)
        {
            if (level is < 2 or > 200)
                throw new System.ComponentModel.DataAnnotations.ValidationException("Укажите чётный уровень от 2 до 200.");

            if (level != Level)
                changeLevel(level);
        }

        protected override void AddLevel()
        {
            if (Level < 200)
                base.AddLevel();
        }

        protected override void RemoveLevel()
        {
            if (Level > 2)
                base.RemoveLevel();
        }

        protected override void ResetModifications() => reset();
    }
}
