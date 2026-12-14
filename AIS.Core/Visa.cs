using System.ComponentModel;
namespace AIS.Core;

/// <summary>
/// Класс, описывающий Визы
/// </summary>
public class Visa : IDomainObject
{
    /// <summary>
    /// Уникальный идентификатор Визы
    /// </summary>
    public int? Id { get; set; }

    /// <summary>
    /// Идентификатор паспорта, чтобы привязать к нему.
    /// </summary>
    public int PassportId { get; set; }

    /// <summary>
    /// Объект паспорта, к которому привязана виза.
    /// </summary>
    public Passport? Passport { get; set; }

    /// <summary>
    /// Код страны, в которую он может доехать.
    /// </summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>
    /// Тип визы.
    /// </summary>
    public VisaType? Type { get; set; }

    /// <summary>
    /// Номер самой визы
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// Дата выдачи визы
    /// </summary>
    public DateTime? IssueDate { get; set; }

    /// <summary>
    /// Дата с которой виза разрешает въезд
    /// </summary>
    public DateTime ValidFrom { get; set; }

    /// <summary>
    /// Дата до которой разрешено пребывание в стране
    /// </summary>
    public DateTime ValidTo { get; set; }

    /// <summary>
    /// Статус визы (изменяется государством)
    /// </summary>
    public VisaStatus Status { get; set; }

    public Visa() {}

    public Visa (
        int passport_id,
        string country,
        VisaType visa_type,
        VisaStatus visa_status,
        string number,
        DateTime issue_date,
        DateTime valid_from,
        DateTime valid_to
    )
    {
        PassportId = passport_id;    
        Country = country;
        Type = visa_type;
        Status = visa_status;
        Number = number;
        IssueDate = issue_date;
        ValidFrom = valid_from;
        ValidTo = valid_to;
    }
}

/// <summary>
/// Тип статусы визы
/// </summary>
public enum VisaStatus
{
    [Description("Активна")] Active,
    [Description("Отклонена")] Cancelled,
    [Description("Истек строк действия")] Expired,
}

/// <summary>
/// Тип самой визы
/// </summary>
public enum VisaType
{
    [Description("Туристическая")] Tourist,
    [Description("Деловая")] Business,
    [Description("Учебная")] Student,
    [Description("Рабочая")] Work,
    [Description("Транзитная")] Transit,
    [Description("Гостевая")] Family,
    [Description("Дипломатическая")] Diplomatic,
    [Description("Медицинская")] Medical
}