using AIS.Core;
using System.Collections.ObjectModel;
using System.Windows;

using AIS.DataAccessLayer;\nusing AIS.Core.Contracts;\nusing Microsoft.Extensions.DependencyInjection;

namespace AIS.Wpf;

/// <summary>
/// Главное окно приложения для просмотра и управления паспортами.
/// Предоставляет операции создания, редактирования, удаления,
/// импорта из MRZ и группировки паспортов по гражданству.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// Экземпляр бизнес-логики AIS.Core, выполняющий операции с паспортами.
    /// Используется один экземпляр на протяжении жизни главного окна.
    /// </summary>
    private readonly BusinessLogic _logic;

    /// <summary>
    /// Коллекция паспортов, отображаемая в таблице главного окна.
    /// ObservableCollection уведомляет интерфейс об изменениях коллекции.
    /// </summary>
    public ObservableCollection<Passport> Passports { get; } = new();

    /// <summary>
    /// Инициализирует главное окно, устанавливает контекст данных
    /// и загружает список паспортов из бизнес-логики.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();

        // View знает только абстракцию IUnitOfWork, а создание BusinessLogic
        // и внедрение зависимости выполняются DI-контейнером бизнес-слоя.
        BusinessLogicContainer.Build(services =>
            services.AddSingleton<IUnitOfWork, UnitOfWork>());

        _logic = BusinessLogicContainer.GetRequiredService<BusinessLogic>();

        DataContext = this;
        Closed += (_, _) => BusinessLogicContainer.Dispose();
        RefreshPassports();
    }

    /// <summary>
    /// Возвращает выбранный в таблице паспорт или null,
    /// если пользователь не выбрал строку.
    /// </summary>
    private Passport? SelectedPassport => PassportsGrid.SelectedItem as Passport;

    /// <summary>
    /// Повторно загружает паспорта из BusinessLogic в коллекцию интерфейса
    /// и обновляет строку состояния.
    /// </summary>
    private void RefreshPassports()
    {
        Passports.Clear();
        foreach (var passport in _logic.GetPassports())
            Passports.Add(passport);

        StatusText.Text = $"Всего паспортов: {Passports.Count}";
    }

    /// <summary>
    /// Открывает форму создания паспорта. Если пользователь сохраняет форму,
    /// добавляет полученный объект через BusinessLogic и обновляет таблицу.
    /// </summary>
    private void Create_Click(object sender, RoutedEventArgs e)
    {
        var editor = new PassportWindow { Owner = this };
        if (editor.ShowDialog() == true && editor.ResultPassport is not null)
        {
            var created = _logic.CreatePassport(editor.ResultPassport);
            if (created.Id is int passportId)
                SaveVisas(passportId, [], editor.ResultVisas);
            RefreshPassports();
        }
    }

    /// <summary>
    /// Открывает форму редактирования выбранного паспорта.
    /// При подтверждении заменяет данные паспорта через BusinessLogic.
    /// </summary>
    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        var selected = SelectedPassport;
        if (selected?.Id is not int id)
        {
            MessageBox.Show("Сначала выберите паспорт.", "Нет выбора",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var currentVisas = _logic.GetVisas(id);
        var editor = new PassportWindow(selected, currentVisas) { Owner = this };
        if (editor.ShowDialog() == true && editor.ResultPassport is not null)
        {
            _logic.UpdatePassport(id, editor.ResultPassport);
            SaveVisas(id, currentVisas, editor.ResultVisas);
            RefreshPassports();
        }
    }


    /// <summary>
    /// Синхронизирует визы паспорта с результатом формы редактирования:
    /// добавляет новые, обновляет существующие и удаляет убранные из списка.
    /// </summary>
    private void SaveVisas(int passportId, IEnumerable<Visa> original, IEnumerable<Visa> edited)
    {
        var originalList = original.ToList();
        var editedList = edited.ToList();
        var editedIds = editedList.Where(v => v.Id.HasValue).Select(v => v.Id!.Value).ToHashSet();

        foreach (var removed in originalList.Where(v => v.Id.HasValue && !editedIds.Contains(v.Id.Value)))
            _logic.DeleteVisa(removed.Id!.Value);

        foreach (var visa in editedList)
        {
            visa.PassportId = passportId;
            if (visa.Id is int visaId)
                _logic.UpdateVisa(visaId, visa);
            else
                _logic.CreateVisa(visa);
        }
    }

    /// <summary>
    /// Запрашивает подтверждение пользователя и удаляет выбранный паспорт
    /// по его идентификатору через BusinessLogic.
    /// </summary>
    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        var selected = SelectedPassport;
        if (selected?.Id is not int id)
        {
            MessageBox.Show("Сначала выберите паспорт.", "Нет выбора",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var answer = MessageBox.Show(
            $"Удалить паспорт № {selected.PassportNumber}?",
            "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (answer == MessageBoxResult.Yes)
        {
            _logic.DeletePassport(id);
            RefreshPassports();
        }
    }

    /// <summary>
    /// Открывает диалог ввода двух строк MRZ формата TD3,
    /// разбирает их методом MrzParser.ParseMRZ_TD3 и добавляет полученный паспорт.
    /// Показывает сообщение, если разбор MRZ завершается ошибкой.
    /// </summary>
    private void ImportMrz_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new MRZDialog { Owner = this };
        if (dialog.ShowDialog() != true)
            return;

        try
        {
            var passport = MrzParser.ParseMRZ_TD3(dialog.MrzLine1, dialog.MrzLine2);
            _logic.CreatePassport(passport);
            RefreshPassports();
            MessageBox.Show("Паспорт успешно распознан и добавлен.",
                "Импорт MRZ", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось распознать MRZ:\n{ex.Message}",
                "Ошибка MRZ", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Открывает отдельное окно со всеми паспортами, сгруппированными по гражданству.
    /// </summary>
    private void Group_Click(object sender, RoutedEventArgs e)
    {
        var window = new GroupingWindow(_logic.GetPassports()) { Owner = this };
        window.ShowDialog();
    }

    /// <summary>
    /// Сбрасывает возможное представление с результатами группировки
    /// и снова показывает полный список паспортов.
    /// </summary>
    private void Refresh_Click(object sender, RoutedEventArgs e) => RefreshPassports();
}   
