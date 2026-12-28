using AIS.Core.DTO;
using AIS.Presenter;
using AIS.Presenter.ViewModels;
using System.Windows;

namespace AIS.Wpf;

/// <summary>
/// ViewManager явно сопоставляет конкретные ViewModel с окнами WPF.
/// Сопоставление не использует рефлексию или динамические типы.
/// </summary>
public sealed class ViewManager : IViewManager
{
    public void Show(MainViewModel viewModel)
    {
        var view = new MainWindow { DataContext = viewModel };
        Application.Current.MainWindow = view;
        view.Show();
    }

    public bool? ShowDialog(PassportEditorViewModel viewModel)
    {
        var view = new PassportWindow();
        return ShowDialog(viewModel, view);
    }

    public bool? ShowDialog(VisaEditorViewModel viewModel)
    {
        var view = new VisaWindow();
        return ShowDialog(viewModel, view);
    }

    public bool? ShowDialog(MrzImportViewModel viewModel)
    {
        var view = new MRZDialog();
        return ShowDialog(viewModel, view);
    }

    public void ShowDialog(GroupingViewModel viewModel)
    {
        var view = new GroupingWindow { DataContext = viewModel };
        SetOwner(view);
        view.ShowDialog();
    }

    private static bool? ShowDialog<TViewModel>(TViewModel viewModel, View view)
        where TViewModel : ViewModelBase
    {
        view.DataContext = viewModel;
        SetOwner(view);

        EventHandler<CloseRequestedEventArgs> closeHandler = (_, args) =>
        {
            if (view.IsVisible)
                view.DialogResult = args.DialogResult;
        };

        viewModel.CloseRequested += closeHandler;
        try
        {
            return view.ShowDialog();
        }
        finally
        {
            viewModel.CloseRequested -= closeHandler;
        }
    }

    private static void SetOwner(Window view)
    {
        if (Application.Current.MainWindow is not null &&
            Application.Current.MainWindow != view)
        {
            view.Owner = Application.Current.MainWindow;
        }
    }

    public bool ConfirmPassportDeletion(PassportDto passport) =>
        MessageBox.Show(
            $"Удалить паспорт № {passport.PassportNumber}?",
            "Подтверждение удаления",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question) == MessageBoxResult.Yes;

    public bool ConfirmVisaDeletion(VisaDto visa) =>
        MessageBox.Show(
            $"Удалить визу № {visa.Number}?",
            "Подтверждение удаления",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question) == MessageBoxResult.Yes;

    public void ShowMessage(string message, string title, bool isError = false) =>
        MessageBox.Show(
            message,
            title,
            MessageBoxButton.OK,
            isError ? MessageBoxImage.Error : MessageBoxImage.Information);
}
