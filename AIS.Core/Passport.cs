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
    public int? ID { get; set; }

    /// <summary>
    /// Тип документа (чаще всего, "P" для паспорта).
    /// По спецификации TD: Document Type. MRZ1: 1-2 симв.
    /// </summary>
    public string Type { get; set; }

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
    /// Разбирает MRZ (Machine Readable Zone) паспорта в формате TD3
    /// </summary>
    /// <param name="mrz1">Первая строка MRZ (44 символ
    /// </param>
    /// <param name="mrz2">Вторая строка MRZ (44 символ)</param>
    /// <returns>Объект Passport с заполненными полями</returns>
    static public Passport ParseMRZ_TD3(string mrz1, string mrz2)
    {
        if (mrz1.Length != 44 || mrz2.Length != 44)
            throw new ArgumentException("MRZ lines must be exactly 44 characters long.");

        Passport passport = new Passport();

        // Разбор первой строки MRZ
        passport.Type = mrz1.Substring(0, 2).Replace("<", "");
        passport.IssuingAuthority = mrz1.Substring(2, 3);
        
        passport.Surname = mrz1.Substring(5, mrz1.IndexOf("<<") - 5).Replace("<", " ");
        passport.GivenNames = mrz1.Substring(mrz1.IndexOf("<<") + 2).Replace("<", " ");
        
        // Разбор второй строки MRZ

        passport.PassportNumber = mrz2.Substring(0, 9).Replace("<", "");
        if (int.Parse(mrz2.Substring(9, 1)) != CalculateCheckDigit(passport.PassportNumber))
            throw new ArgumentException("Invalid passport number check digit.");

        passport.Nationality = mrz2.Substring(10, 3);
        passport.Sex = mrz2.Substring(20, 1);

        passport.DateOfBirth = DateTime.ParseExact(mrz2.Substring(13, 6), "yyMMdd", null);
        if (int.Parse(mrz2.Substring(19, 1)) != CalculateCheckDigit(mrz2.Substring(13, 6)))
            throw new ArgumentException("Invalid date of birth check digit.");

        passport.ExpiryDate = DateTime.ParseExact(mrz2.Substring(21, 6), "yyMMdd", null);
        if (int.Parse(mrz2.Substring(27, 1)) != CalculateCheckDigit(mrz2.Substring(21, 6)))
            throw new ArgumentException("Invalid expiry date check digit.");

        passport.PersonalNumber = mrz2.Substring(28, 14).Replace("<", "");
        if (int.Parse(mrz2.Substring(42, 1)) != CalculateCheckDigit(mrz2.Substring(28, 14)))
            throw new ArgumentException("Invalid personal number check digit.");

        // Общая проверка контрольной цифры для всей MRZ
        if (
            int.Parse(mrz2.Substring(43, 1)) != CalculateCheckDigit(
                    mrz2.Substring(0, 10) +
                    mrz2.Substring(13, 7) +
                    mrz2.Substring(21, 22)
                )
            )
            throw new ArgumentException("Invalid MRZ.");

        return passport;
    }

    /// <summary>
    /// Вычисляет контрольную цифру для заданного значения в MRZ.
    /// </summary>
    /// <param name="value">Строка, для которой нужно вычислить контрольную цифру.</param>
    /// <returns>Контрольная цифра (0-9).</
    public static int CalculateCheckDigit(string value)
    {
        int[] weights = [7, 3, 1];
        int sum = 0;

        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];

            int charValue = c switch
            {
                >= '0' and <= '9' => c - '0',
                >= 'A' and <= 'Z' => c - 'A' + 10,
                '<' => 0,
                _ => throw new ArgumentException(
                    $"Invalid MRZ character: {c}")
            };

            sum += charValue * weights[i % 3];
        }

        return sum % 10;
    }
}
