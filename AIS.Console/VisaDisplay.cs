using AIS.Core;

/// <summary>
/// Статические словари для читаемого отображения типов и статусов виз.
/// Аналог DocumentTypes.DocumentTypesToText, но без рефлексии.
/// </summary>
static class VisaDisplay
{
    public static readonly Dictionary<VisaType, string> VisaTypeToText = new()
    {
        [VisaType.Tourist] = "Туристическая",
        [VisaType.Business] = "Деловая",
        [VisaType.Student] = "Учебная",
        [VisaType.Work] = "Рабочая",
        [VisaType.Transit] = "Транзитная",
        [VisaType.Family] = "Гостевая",
        [VisaType.Diplomatic] = "Дипломатическая",
        [VisaType.Medical] = "Медицинская"
    };

    public static readonly Dictionary<VisaStatus, string> VisaStatusToText = new()
    {
        [VisaStatus.Active] = "Активна",
        [VisaStatus.Cancelled] = "Отклонена",
        [VisaStatus.Expired] = "Истёк срок действия"
    };

    public static string TypeText(VisaType? type)
    {
        if (type == null) return "—";
        return VisaTypeToText.TryGetValue(type.Value, out var text) ? text : type.Value.ToString();
    }

    public static string StatusText(VisaStatus status)
    {
        return VisaStatusToText.TryGetValue(status, out var text) ? text : status.ToString();
    }
}