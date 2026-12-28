using AIS.Core.DTO;
using AIS.Presenter.ViewModels;

namespace AIS.Presenter;

/// <summary>
/// Контракт навигации. Реализация находится в WPF-проекте и знает конкретные View.
/// </summary>
public interface IViewManager
{
    void Show(MainViewModel viewModel);
    bool? ShowDialog(PassportEditorViewModel viewModel);
    bool? ShowDialog(VisaEditorViewModel viewModel);
    bool? ShowDialog(MrzImportViewModel viewModel);
    void ShowDialog(GroupingViewModel viewModel);

    bool ConfirmPassportDeletion(PassportDto passport);
    bool ConfirmVisaDeletion(VisaDto visa);
    void ShowMessage(string message, string title, bool isError = false);
}
