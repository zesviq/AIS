using System.Windows.Input;
using AIS.Presenter.Commands;

namespace AIS.Presenter.ViewModels;

/// <summary>ViewModel диалога ввода MRZ-строк формата TD3.</summary>
public sealed class MrzImportViewModel : ViewModelBase
{
    private readonly ViewModelManager _viewModels;
    private string _firstLine = string.Empty;
    private string _secondLine = string.Empty;

    public string FirstLine
    {
        get => _firstLine;
        set => SetProperty(ref _firstLine, value);
    }

    public string SecondLine
    {
        get => _secondLine;
        set => SetProperty(ref _secondLine, value);
    }

    public ICommand ParseCommand { get; }

    public MrzImportViewModel(ViewModelManager viewModels)
    {
        _viewModels = viewModels ?? throw new ArgumentNullException(nameof(viewModels));
        ParseCommand = new RelayCommand(Parse);
    }

    private void Parse()
    {
        FirstLine = FirstLine.Trim().ToUpperInvariant();
        SecondLine = SecondLine.Trim().ToUpperInvariant();

        if (FirstLine.Length != 44 || SecondLine.Length != 44)
        {
            _viewModels.ShowMessage(
                "Обе строки MRZ должны содержать ровно 44 символа.",
                "Неверная длина");
            return;
        }

        RequestClose(true);
    }
}
