using System.ComponentModel;
using AIS.Core.DTO;

namespace AIS.Presenter.ViewModels;

/// <summary>ViewModel окна группировки паспортов по коду гражданства.</summary>
public sealed class GroupingViewModel : ViewModelBase
{
    public BindingList<PassportGroupViewModel> Groups { get; } = new();
    public string SummaryText { get; }

    public GroupingViewModel(IReadOnlyDictionary<string, IReadOnlyList<PassportDto>> groups)
    {
        foreach (var group in groups
                     .OrderBy(item => item.Key, StringComparer.OrdinalIgnoreCase))
        {
            var nationality = string.IsNullOrWhiteSpace(group.Key)
                ? "Не указано"
                : group.Key.Trim();

            var passports = group.Value
                .OrderBy(passport => passport.Surname, StringComparer.OrdinalIgnoreCase)
                .ThenBy(passport => passport.GivenNames, StringComparer.OrdinalIgnoreCase)
                .ToList();

            Groups.Add(new PassportGroupViewModel(nationality, passports));
        }

        var total = Groups.Sum(group => group.Passports.Count);
        SummaryText = $"Всего паспортов: {total} · Групп по гражданству: {Groups.Count}";
    }
}

/// <summary>Одна группа паспортов и её список DTO.</summary>
public sealed class PassportGroupViewModel : ViewModelBase
{
    public string Nationality { get; }
    public BindingList<PassportDto> Passports { get; }

    public PassportGroupViewModel(string nationality, IReadOnlyList<PassportDto> passports)
    {
        Nationality = nationality;
        Passports = new BindingList<PassportDto>(passports.ToList());
    }
}
