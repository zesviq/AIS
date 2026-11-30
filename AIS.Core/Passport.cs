namespace AIS.Core;

/// <summary>
/// Класс, представляющий паспорт и его данные, извлеченные из MRZ (Machine Readable Zone).
/// В основном используется для паспортов формата TD3, которые имеют две строки MRZ по 44 символа каждая.
/// Документация по спецификации TD3 (Англ.): https://www.icao.int/sites/default/files/publications/DocSeries/9303_p4_cons_en.pdf
/// На русском языке: https://www.icao.int/sites/default/files/publications/DocSeries/9303_p4_cons_ru.pdf
/// </summary>
public class Passport : IDomainObject
{
    /// <summary>
    /// Уникальный идентификатор объекта в базе данных.
    /// </summary>
    public int? Id { get; set; }

    /// <summary>
    /// Тип документа (чаще всего, "P" для паспорта).
    /// По спецификации TD: Document Type. MRZ1: 1-2 симв.
    /// </summary>
    public DocumentTypes.DocumentType Type { get; set; }

    /// <summary>
    /// Код страны или организации, выдавшей паспорт (например, "RUS" для России).
    /// По спецификации TD: Issuing State or organization. MRZ1: 3-5 симв.
    /// </summary>
    public string? IssuingAuthority { get; set; }

    /// <summary>
    /// Фамилия владельца паспорта.
    /// По спецификации TD: Surname. MRZ1: 1-39 сим
    /// </summary>
    public string Surname { get; set; }

    /// <summary>
    /// Имя владельца паспорта.
    /// По спецификации TD: Given Names. MRZ1: 1-39 сим
    /// </summary>
    public string GivenNames { get; set; }

    /// <summary>
    /// Уникальный номер паспорта, выдавшей страной или организацией. Может содержать буквы и цифры.
    /// По спецификации TD: Passport Number. MRZ2: 1-9 симв. (с проверочной цифрой на 10-й позиции)
    /// </summary>
    public string PassportNumber { get; set; }
    
    /// <summary>
    /// Код страны гражданства владельца паспорта (например, "RUS" для России).
    /// По спецификации TD: Nationality. MRZ2: 11-13 сим
    /// </summary>
    public string Nationality { get; set; }

    /// <summary>
    /// Пол владельца паспорта (M - мужской, F - женский, < - не указан).
    /// По спецификации TD: Sex. MRZ2: 21 симв.
    /// </summary>
    public string? Sex { get; set; }

    /// <summary>
    /// Место рождения владельца паспорта
    /// По спецификации TD: Place of Birth. Не указано в MRZ, но может быть добавлено в расширенных данных.
    /// </summary>
    public string? PlaceOfBirth { get; set; }
    
    /// <summary>
    /// Личный номер владельца паспорта (если имеется). Может содержать буквы и цифры.
    /// По сути расширяемое поле, которое может использоваться для хранения дополнительной информации о владельце паспорта.
    /// По спецификации TD: Personal Number. MRZ2: 29-42 сим
    /// </summary>
    public string? PersonalNumber { get; set; }

    /// <summary>
    /// Дата выдачи паспорта.
    /// По спецификации TD: Date of Issue. Не указано в MRZ, но может быть добавлено в расширенных данных.
    /// </summary>
    public DateTime DateOfIssue { get; set; }

    /// <summary>
    /// Дата истечения срока действия паспорта.
    /// По спецификации TD: Expiry Date. MRZ2: 22-27 симв. (с проверочной цифрой на 28-й позиции)
    /// </summary>
    public DateTime ExpiryDate { get; set; }

    /// <summary>
    /// Дата рождения владельца паспорта.
    /// По спецификации TD: Date of Birth. MRZ2: 14-19
    /// </summary>
    public DateTime DateOfBirth { get; set; }

    /// <summary>
    /// Список виз, связанных с данным паспортом. Каждая виза содержит информацию о стране, типе визы, номере визы, датах действия и статусе.
    /// </summary>
    public ICollection<Visa> Visas { get; set; } = new List<Visa>();

    /// <summary>
    /// Инициализирует новый экземпляр класса Passport с пустыми значениями для всех свойств.
    /// </summary>
    public Passport()
    {
        Type = DocumentTypes.DocumentType.NationalPassport;
        IssuingAuthority = string.Empty;
        Surname = string.Empty;
        GivenNames = string.Empty;
        PassportNumber = string.Empty;
        Nationality = string.Empty;
        Sex = string.Empty;
        PlaceOfBirth = string.Empty;
        PersonalNumber = string.Empty;
        DateOfIssue = DateTime.MinValue;
        ExpiryDate = DateTime.MinValue;
        DateOfBirth = DateTime.MinValue;
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса Passport с указанными значениями для всех свойств.
    /// </summary>
    /// <param name="type">Тип паспорта (документа)</param>
    /// <param name="issuingAuthority">Орган, выдавший паспорт</param>
    /// <param name="surname">Фамилия владельца паспорта</param>
    /// <param name="givenNames">Имена владельца паспорта</param>
    /// <param name="passportNumber">Номер паспорта</param>
    /// <param name="nationality">Национальность владельца паспорта</param>
    /// <param name="sex">Пол владельца паспорта</param>
    /// <param name="dateOfBirth">Дата рождения владельца паспорта</param>
    /// <param name="dateOfIssue">Дата выдачи паспорта</param>
    /// <param name="expiryDate">Дата истечения срока действия паспорта</param>
    /// <param name="personalNumber">Личный номер владельца паспорта</param>
    /// <param name="placeOfBirth">Место рождения владельца паспорта</param>
    public Passport(
        DocumentTypes.DocumentType type, 
        string issuingAuthority, 
        string surname, 
        string givenNames, 
        string passportNumber, 
        string nationality, 
        string sex, 
        DateTime dateOfBirth, 
        DateTime dateOfIssue,
        DateTime expiryDate,
        string personalNumber = "", 
        string placeOfBirth = ""
        )
    {
        Type = type;
        IssuingAuthority = issuingAuthority;
        Surname = surname;
        GivenNames = givenNames;
        PassportNumber = passportNumber;
        Nationality = nationality;
        Sex = sex;
        DateOfBirth = dateOfBirth;
        DateOfIssue = dateOfIssue;
        ExpiryDate = expiryDate;
        PersonalNumber = personalNumber;
        PlaceOfBirth = placeOfBirth;
    }
}
