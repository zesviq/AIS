using AIS.Core.Contracts;
using AIS.Core.DTO;
using AIS.Presenter.ViewModels;

namespace AIS.Presenter;

/// <summary>
/// Создаёт ViewModel и передаёт их ViewManager для показа соответствующих View.
/// Связывание View и ViewModel выполняется явно, без рефлексии.
/// </summary>
public sealed class ViewModelManager : IDisposable
{
    private readonly IApplicationModel _model;
    private readonly IViewManager _views;
    private MainViewModel? _mainViewModel;

    public ViewModelManager(IApplicationModel model, IViewManager views)
    {
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _views = views ?? throw new ArgumentNullException(nameof(views));
    }

    public void Start()
    {
        if (_mainViewModel is not null)
            throw new InvalidOperationException("Главное представление уже запущено.");

        _mainViewModel = new MainViewModel(_model, this);
        _views.Show(_mainViewModel);
    }

    public PassportEditorViewModel CreatePassportEditor(PassportDto? passport, IReadOnlyList<VisaDto> visas) =>
        new(passport, visas, this);

    public VisaEditorViewModel CreateVisaEditor(VisaDto? visa) => new(visa, this);

    public MrzImportViewModel CreateMrzImport() => new(this);

    public GroupingViewModel CreateGrouping(IReadOnlyDictionary<string, IReadOnlyList<PassportDto>> groups) =>
        new(groups);

    public bool? ShowDialog(PassportEditorViewModel viewModel) => _views.ShowDialog(viewModel);
    public bool? ShowDialog(VisaEditorViewModel viewModel) => _views.ShowDialog(viewModel);
    public bool? ShowDialog(MrzImportViewModel viewModel) => _views.ShowDialog(viewModel);
    public void ShowDialog(GroupingViewModel viewModel) => _views.ShowDialog(viewModel);

    public bool ConfirmPassportDeletion(PassportDto passport) => _views.ConfirmPassportDeletion(passport);
    public bool ConfirmVisaDeletion(VisaDto visa) => _views.ConfirmVisaDeletion(visa);
    public void ShowMessage(string message, string title, bool isError = false) =>
        _views.ShowMessage(message, title, isError);

    public void Dispose()
    {
        _mainViewModel?.Dispose();
        _mainViewModel = null;
    }
}
