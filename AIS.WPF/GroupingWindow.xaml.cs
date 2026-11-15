using AIS.Core;
using System.Collections.ObjectModel;
using System.Windows;

namespace AIS.Wpf;

/// <summary>
/// Отдельное окно, отображающее все паспорта, разделённые на группы по гражданству.
/// </summary>
public partial class GroupingWindow : Window
{
    public ObservableCollection<NationalityGroup> Groups { get; } = new();

    public GroupingWindow(IEnumerable<Passport> passports)
    {
        InitializeComponent();
        DataContext = this;

        foreach (var group in passports
                     .GroupBy(p => string.IsNullOrWhiteSpace(p.Nationality)
                         ? "Не указано" : p.Nationality.Trim())
                     .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase))
        {
            Groups.Add(new NationalityGroup(group.Key,
                new ObservableCollection<Passport>(group.OrderBy(p => p.Surname)
                    .ThenBy(p => p.GivenNames))));
        }

        var total = Groups.Sum(g => g.Passports.Count);
        SummaryText.Text = $"Всего паспортов: {total} · Групп по гражданству: {Groups.Count}";
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}

/// <summary>
/// Группа паспортов с одинаковым кодом гражданства.
/// </summary>
public sealed class NationalityGroup
{
    public string Nationality { get; }
    public ObservableCollection<Passport> Passports { get; }

    public NationalityGroup(string nationality, ObservableCollection<Passport> passports)
    {
        Nationality = nationality;
        Passports = passports;
    }
}
