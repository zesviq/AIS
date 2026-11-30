using System.Reflection;

namespace AIS.Core;
using AIS.Core.Contracts;

public class Logic {

    /// <summary>
    /// Список паспортов, хранящийся в памяти. В будущем будет заменен на базу данных.
    /// </summary>
    private readonly IRepository<Passport> passportRepository;
    private readonly IVisaRepository visaRepository;

    /// <summary>
    /// Возвращает список всех паспортов, хранящихся в памяти. В будущем будет заменен на запрос к базе данных.
    /// </summary>
    /// <returns>Список паспортов</returns>
    public List<Passport> GetPassports()
    {
        return passportRepository.ReadAll().ToList();
    }

    /// <summary>
    /// Возвращает паспорт по его уникальному идентификатору. В будущем будет заменен на запрос к базе данных.
    /// </summary>
    /// <param name="id">Уникальный идентификатор паспорта</param>
    /// <returns>Экземпляр паспорта или null, если не найден</returns>
    public Passport? GetPassport(int id)
    {
        return passportRepository.ReadById(id);
    }

    /// <summary>
    /// Создает новый паспорт и добавляет его в список паспортов. ID паспорта будет присвоен автоматически.
    /// </summary>
    /// <param name="passport">Экземпляр паспорта</param>
    /// <returns></returns>
    public Passport CreatePassport(Passport passport)
    {
        passportRepository.Add(passport);
        return passport;
    }

    /// <summary>
    /// Удаляет паспорт из списка паспортов.
    /// </summary>
    /// <param name="id">Уникальный идентификатор паспорта</param>
    /// <returns></returns>
    public bool DeletePassport(int id)
    {
        var passport = passportRepository.ReadById(id);

        if (passport == null)
            return false;

        foreach (var visa in GetVisas(id))
        {
            visaRepository.Delete(visa);
        }

        passportRepository.Delete(passport);

        return true;
    }

    /// <summary>
    /// Обновляет паспорт в списке паспортов. Требует полностью нового объекта.
    /// </summary>
    /// <param name="id">Уникальный идентификатор паспорта в списке паспортов (в будущем и БД)</param>
    /// <param name="updatedPassport">Экземпляр паспорта, который будет вставлен заместо старого.</param>
    /// <returns>Экземпляр паспорта из списка со своим ID в случае, если он существует. Иначе Null.</returns>
    public Passport? UpdatePassport(int id, Passport updatedPassport)
    {
        var existingPassport = passportRepository.ReadById(id);

        if (existingPassport == null)
            return null;

        updatedPassport.Id = id;
        passportRepository.Update(updatedPassport);

        return updatedPassport;
    }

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

    /// <summary>
    /// Группирует паспорта по национальности.
    /// </summary>
    /// <returns>Словарь, где ключ - национальность, а значение - список паспортов с этой национальностью.</returns>
    public Dictionary<string, List<Passport>> GroupPassportsByNationality()
    {
        return passportRepository.ReadAll()
            .GroupBy(passport => passport.Nationality)
            .ToDictionary(group => group.Key, group => group.ToList());
    }

    // Работа с визами

    /// <summary>
    /// Создает новую визу и добавляет её в список. ID визы будет присвоен автоматически.
    /// </summary>
    /// <param name="visa">Экземпляр визы</param>
    /// <returns>Экземпляр визы с присвоенным ID</returns>
    public Visa CreateVisa(Visa visa)
    {
        visaRepository.Add(visa);
        return visa;
    }

    /// <summary>
    /// Удаляет визу из списка по её уникальному идентификатору.
    /// </summary>
    /// <param name="visa_id">Уникальный идентификатор визы</param>
    /// <returns>true, если виза найдена и удалена; иначе false</returns>
    public bool DeleteVisa(int visa_id)
    {
        var visa = visaRepository.ReadById(visa_id);

        if (visa == null)
            return false;

        visaRepository.Delete(visa);
        return true;
    }

    /// <summary>
    /// Обновляет визу в списке. Требует полностью нового объекта.
    /// </summary>
    /// <param name="visa_id">Уникальный идентификатор визы</param>
    /// <param name="new_visa_state">Экземпляр визы, который будет вставлен заместо старого</param>
    /// <returns>Экземпляр визы из списка со своим ID в случае, если он существует. Иначе null.</returns>
    public Visa? UpdateVisa(int visa_id, Visa new_visa_state)
    {
        var existingVisa = visaRepository.ReadById(visa_id);

        if (existingVisa == null)
            return null;

        new_visa_state.Id = visa_id;
        visaRepository.Update(new_visa_state);

        return new_visa_state;
    }

    /// <summary>
    /// Возвращает визу по её уникальному идентификатору.
    /// </summary>
    /// <param name="visa_id">Уникальный идентификатор визы</param>
    /// <returns>Экземпляр визы или null, если не найден</returns>
    public Visa? GetVisa(int visa_id)
    {
        return visaRepository.ReadById(visa_id);
    }

    /// <summary>
    /// Возвращает список всех виз, привязанных к указанному паспорту.
    /// </summary>
    /// <param name="passport_id">Уникальный идентификатор паспорта</param>
    /// <returns>Список виз для данного паспорта</returns>
    public IReadOnlyList<Visa> GetVisas(int passport_id)
    {
        return visaRepository.GetByPassportId(passport_id).ToList();

        // return visaRepository.ReadAll()
        //     .Where(visa => visa.PassportId == passport_id)
        //     .ToList();
    }

    public Logic(
        IRepository<Passport> passportRepository,
        IVisaRepository visaRepository)
    {
        this.passportRepository = passportRepository;
        this.visaRepository = visaRepository;
    }
}