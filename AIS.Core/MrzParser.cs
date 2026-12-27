namespace AIS.Core;

/// <summary>
/// Отвечает только за разбор машинно-считываемой зоны паспорта формата TD3
/// и проверку контрольных цифр.
/// </summary>
public static class MrzParser
{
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
        string passport_type_string = mrz1.Substring(0, 2).Replace("<", "");

        passport.Type = DocumentTypes.DocumentTypesByCode.ContainsKey(passport_type_string)
            ? DocumentTypes.DocumentTypesByCode[passport_type_string] 
            : throw new ArgumentException($"Unknown document type code: {passport_type_string}");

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
    /// <returns>Контрольная цифра (0-9).</returns>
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

