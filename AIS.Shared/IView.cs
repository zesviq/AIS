using AIS.Core.DTO;

namespace AIS.Shared;

/// <summary>Контракт представления. Не содержит зависимостей от конкретного UI.</summary>
public interface IView
{
    event EventHandler? Loaded;
    event EventHandler? CreatePassportRequested;
    event EventHandler? EditPassportRequested;
    event EventHandler? DeletePassportRequested;
    event EventHandler? ImportMrzRequested;
    event EventHandler? GroupPassportsRequested;
    event EventHandler? RefreshRequested;

    int? SelectedPassportId { get; }
    void DisplayPassports(IReadOnlyList<PassportDto> passports);
    PassportEditorResult? ShowPassportEditor(PassportDto? passport, IReadOnlyList<VisaDto> visas);
    (string FirstLine, string SecondLine)? ShowMrzDialog();
    bool ConfirmPassportDeletion(PassportDto passport);
    void DisplayGroups(IReadOnlyDictionary<string, IReadOnlyList<PassportDto>> groups);
    void ShowMessage(string message, string title, bool isError = false);
}

public sealed class PassportEditorResult
{
    public required PassportDto Passport { get; init; }
    public required IReadOnlyList<VisaDto> Visas { get; init; }
}
