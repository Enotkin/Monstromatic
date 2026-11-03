using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using Monstromatic.Models;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Monstromatic.ViewModels;

public partial class MonsterViewModel : ViewModelBase
{
    public delegate void RemovingMonsterEvent(Guid monsterId);

    private readonly Monster _monster;
    private decimal? _levell;
    private string _editableName;

    public MonsterViewModel(Monster monster)
    {
        _monster = monster;
        Id = _monster.Id;
        CloseCommand = ReactiveCommand.Create(RemoveMonster);
        SkillsVm = monster.Skills.Select(skill => new SkillCounterViewModel(skill)).ToList();
        _editableName = monster.Name;

        this.WhenAnyValue(x => x.IsAlive).Subscribe(_ => RemoveMonster());

        _levell = _monster.Level;
    }

    public List<SkillCounterViewModel> SkillsVm { get; }

    public event RemovingMonsterEvent? RemovingMonsterEventInv;

    public ReactiveCommand<Unit, Unit> CloseCommand { get; }

    public Guid Id { get; }

    public bool IsAlive { get; set; } = true;

    public string Name => _monster.Name;

    public string EditableName
    {
        get => _editableName;
        set => this.RaiseAndSetIfChanged(ref _editableName, value ?? string.Empty);
    }

    public void BeginNameEditing() => EditableName = Name;

    public void CommitNameEditing()
    {
        var newName = EditableName.Trim();
        if (string.IsNullOrWhiteSpace(newName))
        {
            CancelNameEditing();
            return;
        }

        _monster.Rename(newName);
        EditableName = newName;
        this.RaisePropertyChanged(nameof(Name));
    }

    public void CancelNameEditing() => EditableName = Name;

    public decimal? Levell
    {
        get => _levell;
        set
        {
            if (value is null)
            {
                return;
            }

            if (value.Value != decimal.Truncate(value.Value))
            {
                throw new System.ComponentModel.DataAnnotations.ValidationException("Monster level must be an integer.");
            }

            var level = decimal.ToInt32(value.Value);
            MonsterLevelRules.ValidateEvenLevel(level);

            SetLevel(level);
        }
    }

    protected virtual void SetLevel(int level)
    {
        _monster.PersonalLevel = level - _monster.EncounterLevel;
        this.RaiseAndSetIfChanged(ref _levell, (decimal?)level, nameof(Levell));
        this.RaisePropertyChanged(nameof(Level));
        UpdateSkills();
    }

    public int Level => _monster.Level;

    [ReactiveCommand]
    protected virtual void ResetModifications()
    {
        _monster.ResetModifications();
        UpdateLevelAndSkills();
    }

    [ReactiveCommand]
    private void AddLevel()
    {
        _monster.PersonalLevel += 2;
        UpdateLevelAndSkills();
    }

    [ReactiveCommand]
    private void RemoveLevel()
    {
        _monster.PersonalLevel -= 2;
        UpdateLevelAndSkills();
    }

    public void UpdateLevel()
    {
        _levell = _monster.Level;
        this.RaisePropertyChanged(nameof(Level));
        this.RaisePropertyChanged(nameof(Levell));
    }

    public void UpdateLevelAndSkills()
    {
        UpdateLevel();
        UpdateSkills();
    }

    private void UpdateSkills() =>
        SkillsVm.ForEach(skillVm => skillVm.RefreshValue());

    private void RemoveMonster() => RemovingMonsterEventInv?.Invoke(_monster.Id);
}
