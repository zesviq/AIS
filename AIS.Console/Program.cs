using AIS.Core;
using AIS.DataAccessLayer;

/// <summary>
/// Основной класс консольного приложения для управления паспортами.
/// Обеспечивает взаимодействие с пользователем, создание, просмотр,
/// редактирование, удаление и группировку паспортов.
/// </summary>
class Program
{
    /// <summary>
    /// Экземпляр класса Logic, отвечающий за обработку и хранение данных паспортов.
    /// </summary>
    static readonly Logic _logic = new Logic(
        new EntityRepository<Passport>(),
        new EntityRepository<Visa>()
    );

    // static readonly Logic _logic = new Logic(
    //     new DapperRepository<Passport>(),
    //     new DapperRepository<Visa>()
    // );

    /// <summary>
    /// Максимальное количество паспортов, отображаемых на одной странице.
    /// </summary>
    static readonly int passports_per_page = 10;

    /// <summary>
    /// Отображает приветственное сообщение и список доступных действий программы.
    /// </summary>
    static void HelloText()
    {
        Console.WriteLine("""
            Добро пожаловать в систему управления паспортами!
            Выберите действие:
            1. Создать паспорт
            2. Получить список паспортов
            3. Получить паспорт по ID
            4. Изменить паспорт по ID
            5. Группировка по гражданству
            6. Удалить паспорт по ID
            7. Добавить тестовые паспорта
            8. Выйти
            """);
    }

    /// <summary>
    /// Выводит краткую информацию о переданном списке паспортов:
    /// идентификатор, имя, фамилию и гражданство владельца.
    /// </summary>
    /// <param name="passports">Список паспортов для отображения.</param>
    static void PrintPassportList(List<Passport> passports)
    {
        if (passports.Count == 0)
        {
            Console.WriteLine("Паспорта отсутствуют.");
            return;
        }

        foreach (var item in passports)
        {
            Console.WriteLine(
                $"{item.Id} - {item.GivenNames} {item.Surname} ({item.Nationality})"
            );
        }
    }

    /// <summary>
    /// Запрашивает у пользователя целочисленное значение.
    /// Повторяет запрос до получения корректного числа.
    /// </summary>
    /// <param name="message">Текст запроса, отображаемый пользователю.</param>
    /// <returns>Введённое целочисленное значение.</returns>
    static int ReadInt(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out int result))
                return result;

            Console.WriteLine("Введите корректное число.");
        }
    }

    /// <summary>
    /// Запрашивает у пользователя текстовое значение.
    /// При пустом вводе возвращает значение по умолчанию, если оно задано.
    /// </summary>
    /// <param name="message">Текст запроса, отображаемый пользователю.</param>
    /// <param name="defaultValue">Значение, возвращаемое при пустом вводе.</param>
    /// <returns>Введённая строка или значение по умолчанию.</returns>
    static string ReadString(string message, string? defaultValue = null)
    {
        Console.Write(message);

        string value = Console.ReadLine() ?? "";

        return string.IsNullOrWhiteSpace(value)
            ? defaultValue ?? ""
            : value;
    }

    /// <summary>
    /// Запрашивает у пользователя дату и проверяет корректность её формата.
    /// При пустом вводе может использовать переданное значение по умолчанию.
    /// </summary>
    /// <param name="message">Текст запроса, отображаемый пользователю.</param>
    /// <param name="defaultValue">Дата, используемая при пустом вводе.</param>
    /// <returns>Введённая или установленная по умолчанию дата.</returns>
    static DateTime ReadDate(string message, DateTime? defaultValue = null)
    {
        while (true)
        {
            Console.Write(message);

            string input = Console.ReadLine() ?? "";

            if (DateTime.TryParse(input, out DateTime result))
                return result;

            if (string.IsNullOrWhiteSpace(input) && defaultValue.HasValue)
                return defaultValue.Value;

            Console.WriteLine("Введите корректную дату.");
        }
    }

    /// <summary>
    /// Получает список всех паспортов и отображает его с использованием
    /// постраничной навигации. Позволяет перейти между страницами,
    /// открыть паспорт по идентификатору или вернуться в главное меню.
    /// </summary>
    static void GetPassports()
    {
        List<Passport> passport_view = _logic.GetPassports();

        if (passport_view.Count == 0)
        {
            Console.WriteLine("Список паспортов пуст.");
            return;
        }

        int current_page = 0;

        int max_pages = (int)Math.Ceiling(
            (double)passport_view.Count / passports_per_page
        );

        bool working = true;

        while (working)
        {
            Console.Clear();

            Console.WriteLine("Список паспортов:\n");

            PrintPassportList(
                passport_view
                    .Skip(passports_per_page * current_page)
                    .Take(passports_per_page)
                    .ToList()
            );

            Console.WriteLine(
                $"\n{current_page + 1}/{max_pages} " +
                "(n - Следующая, p - Предыдущая, o - Открыть, e - Выход):"
            );

            string input = Console.ReadLine()?.ToLower() ?? "";

            switch (input)
            {
                case "n":
                    if (current_page < max_pages - 1)
                        current_page++;
                    break;

                case "p":
                    if (current_page > 0)
                        current_page--;
                    break;

                case "o":
                    int selected_item = ReadInt("Введите ID паспорта: ");
                    GetPassportById(selected_item);
                    break;

                case "e":
                    working = false;
                    break;
            }
        }
    }

    /// <summary>
    /// Получает и отображает подробную информацию о паспорте по его ID.
    /// Предоставляет возможность перейти к редактированию или удалению паспорта.
    /// </summary>
    /// <param name="selected_item">Идентификатор паспорта.</param>
    static void GetPassportById(int selected_item)
    {
        var passport = _logic.GetPassport(selected_item);

        if (passport == null)
        {
            Console.WriteLine("Паспорт с таким ID не найден.");
            return;
        }

        Console.WriteLine($"""

        -------------------------------------------------------
        ID: {passport.Id}
        Тип: {DocumentTypes.DocumentTypesToText[passport.Type]}
        Номер паспорта: {passport.PassportNumber}
        Орган выдачи: {passport.IssuingAuthority}
        Дата выдачи: {passport.DateOfIssue:d}
        Дата окончания: {passport.ExpiryDate:d}

        Фамилия: {passport.Surname}
        Имена: {passport.GivenNames}
        Гражданство: {passport.Nationality}
        Пол: {passport.Sex}

        Дата рождения: {passport.DateOfBirth:d}
        Место рождения: {passport.PlaceOfBirth}

        Персональный номер: {passport.PersonalNumber}
        -------------------------------------------------------

        """);

        Console.WriteLine("o - Изменить, d - Удалить, e - Выход, v - Работа с визами");

        string input = Console.ReadLine()?.ToLower() ?? "";

        switch (input)
        {
            case "o":
                ModifyPassport(selected_item);
                break;

            case "d":
                DeletePassport(selected_item);
                break;

            case "v":
                VisaMenu(selected_item);
                break;

            default:
                break;
        }
    }

    /// <summary>
    /// Запрашивает у пользователя данные паспорта и формирует новый объект Passport.
    /// При редактировании позволяет использовать существующие значения
    /// в качестве значений по умолчанию.
    /// </summary>
    /// <param name="oldPassport">Существующий паспорт для использования его данных при редактировании.</param>
    /// <returns>Объект Passport с введёнными пользователем данными.</returns>
    static Passport ReadPassport(Passport? oldPassport = null)
    {
        var passport = new Passport();

        Console.WriteLine("\nВведите данные паспорта.");
        Console.WriteLine("Для сохранения старого значения нажмите Enter.\n");

        Console.WriteLine("Тип документа:");

        foreach (var type in DocumentTypes.DocumentTypesToText)
        {
            Console.WriteLine($"{(int)type.Key} - {type.Value}");
        }

        while (true)
        {
            string typeInput = ReadString(
                "Тип: ",
                oldPassport != null
                    ? ((int)oldPassport.Type).ToString()
                    : "0"
            );

            if (int.TryParse(typeInput, out int typeValue) &&
                Enum.IsDefined(typeof(DocumentTypes.DocumentType), typeValue))
            {
                passport.Type = (DocumentTypes.DocumentType)typeValue;
                break;
            }

            Console.WriteLine("Некорректный тип документа.");
        }

        passport.IssuingAuthority = ReadString(
            "Орган выдачи: ",
            oldPassport?.IssuingAuthority
        );

        passport.Surname = ReadString(
            "Фамилия: ",
            oldPassport?.Surname
        );

        passport.GivenNames = ReadString(
            "Имена: ",
            oldPassport?.GivenNames
        );

        passport.PassportNumber = ReadString(
            "Номер паспорта: ",
            oldPassport?.PassportNumber
        );

        passport.Nationality = ReadString(
            "Гражданство: ",
            oldPassport?.Nationality
        );

        passport.Sex = ReadString(
            "Пол (M/F): ",
            oldPassport?.Sex
        );

        passport.DateOfBirth = ReadDate(
            "Дата рождения (дд.мм.гггг): ",
            oldPassport?.DateOfBirth
        );

        passport.DateOfIssue = ReadDate(
            "Дата выдачи (дд.мм.гггг): ",
            oldPassport?.DateOfIssue
        );

        passport.ExpiryDate = ReadDate(
            "Дата окончания (дд.мм.гггг): ",
            oldPassport?.ExpiryDate
        );

        passport.PersonalNumber = ReadString(
            "Персональный номер: ",
            oldPassport?.PersonalNumber
        );

        passport.PlaceOfBirth = ReadString(
            "Место рождения: ",
            oldPassport?.PlaceOfBirth
        );

        return passport;
    }

    /// <summary>
    /// Создаёт новый паспорт на основании данных, введённых пользователем вручную,
    /// и добавляет его в систему через Logic.
    /// </summary>
    static void CreatePassport()
    {
        Passport passport = ReadPassport();

        var created = _logic.CreatePassport(passport);

        Console.WriteLine($"\nПаспорт успешно создан. ID: {created.Id}");
    }

    /// <summary>
    /// Запрашивает у пользователя строку MRZ и проверяет её длину.
    /// Повторяет запрос до получения строки из 44 символов.
    /// </summary>
    /// <param name="message">Текст запроса, отображаемый пользователю.</param>
    /// <returns>Строка MRZ длиной 44 символа.</returns>
    static string ReadMRZLine(string message)
    {
        while (true)
        {
            Console.Write(message);

            string input = Console.ReadLine() ?? "";

            if (input.Length == 44)
                return input;

            Console.WriteLine(
                "Строка MRZ должна содержать ровно 44 символа."
            );
        }
    }

    /// <summary>
    /// Создаёт паспорт на основании двух строк MRZ формата TD3.
    /// Выполняет разбор данных и проверку контрольных цифр через Logic.
    /// Перед сохранением предоставляет пользователю возможность проверить
    /// распознанные данные и подтвердить создание паспорта.
    /// </summary>
    static void CreatePassportFromMRZ()
    {
        Console.WriteLine("\nВведите данные MRZ (TD3):");

        string mrz1 = ReadMRZLine("Первая строка: ");
        string mrz2 = ReadMRZLine("Вторая строка: ");

        try
        {
            Passport passport = Logic.ParseMRZ_TD3(mrz1, mrz2);

            Console.WriteLine("\nРаспознанные данные:");

            Console.WriteLine($"""
                Тип документа: {DocumentTypes.DocumentTypesToText[passport.Type]}
                Орган выдачи: {passport.IssuingAuthority}
                Фамилия: {passport.Surname}
                Имена: {passport.GivenNames}
                Номер паспорта: {passport.PassportNumber}
                Гражданство: {passport.Nationality}
                Пол: {passport.Sex}
                Дата рождения: {passport.DateOfBirth:d}
                Дата окончания: {passport.ExpiryDate:d}
                Персональный номер: {passport.PersonalNumber}
                """);

            Console.Write("\nСохранить паспорт? (y/n): ");

            string confirmation = Console.ReadLine()?.ToLower() ?? "";

            if (confirmation != "y")
            {
                Console.WriteLine("Создание отменено.");
                return;
            }

            var created = _logic.CreatePassport(passport);

            Console.WriteLine(
                $"Паспорт успешно создан. ID: {created.Id}"
            );
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка при разборе MRZ: {ex.Message}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Ошибка формата данных MRZ: {ex.Message}");
        }
    }

    /// <summary>
    /// Отображает меню выбора способа создания паспорта:
    /// вручную или посредством распознавания MRZ формата TD3.
    /// </summary>
    static void CreatePassportMenu()
    {
        Console.WriteLine("""
            
            Способ создания паспорта:
            1. Вручную
            2. Через MRZ (TD3)
            0. Назад
            """);

        string input = Console.ReadLine() ?? "";

        switch (input)
        {
            case "1":
                CreatePassport();
                break;

            case "2":
                CreatePassportFromMRZ();
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Неизвестная команда.");
                break;
        }
    }

    /// <summary>
    /// Изменяет существующий паспорт по его идентификатору.
    /// Получает новые данные и передаёт обновлённый объект в Logic.
    /// </summary>
    /// <param name="selected_item">Идентификатор изменяемого паспорта.</param>
    static void ModifyPassport(int selected_item)
    {
        var oldPassport = _logic.GetPassport(selected_item);

        if (oldPassport == null)
        {
            Console.WriteLine("Паспорт не найден.");
            return;
        }

        Passport updatedPassport = ReadPassport(oldPassport);

        var result = _logic.UpdatePassport(
            selected_item,
            updatedPassport
        );

        if (result != null)
            Console.WriteLine("Паспорт успешно обновлен.");
        else
            Console.WriteLine("Не удалось обновить паспорт.");
    }

    /// <summary>
    /// Удаляет паспорт по его идентификатору после предварительного
    /// отображения информации о нём и подтверждения действия пользователем.
    /// </summary>
    /// <param name="selected_item">Идентификатор удаляемого паспорта.</param>
    static void DeletePassport(int selected_item)
    {
        var passport = _logic.GetPassport(selected_item);

        if (passport == null)
        {
            Console.WriteLine("Паспорт не найден.");
            return;
        }

        Console.WriteLine($"""

            Вы собираетесь удалить следующий паспорт:

            ID: {passport.Id}
            Фамилия: {passport.Surname}
            Имена: {passport.GivenNames}
            Номер паспорта: {passport.PassportNumber}
            Гражданство: {passport.Nationality}

            ВНИМАНИЕ: Это действие нельзя отменить!

            """);

        Console.Write("Подтвердите удаление (y/n): ");

        string input = Console.ReadLine()?.ToLower() ?? "";

        if (input != "y")
        {
            Console.WriteLine("Удаление отменено.");
            return;
        }

        bool result = _logic.DeletePassport(selected_item);

        if (result)
            Console.WriteLine("Паспорт успешно удален.");
        else
            Console.WriteLine("Не удалось удалить паспорт.");
    }

    /// <summary>
    /// Получает список паспортов, сгруппированных по гражданству,
    /// и отображает каждую группу отдельно.
    /// </summary>
    static void GroupPassports()
    {
        var groups = _logic.GroupPassportsByNationality();

        if (groups.Count == 0)
        {
            Console.WriteLine("Паспорта отсутствуют.");
            return;
        }

        foreach (var group in groups)
        {
            Console.WriteLine($"\nГражданство: {group.Key}");
            PrintPassportList(group.Value);
        }
    }


    /// <summary>
    /// Обеспечивает работу главного меню приложения.
    /// Обрабатывает команды пользователя и вызывает соответствующие
    /// методы для выполнения операций с паспортами.
    /// </summary>
    static void Step()
    {
        while (true)
        {
            Console.Write("\nВыберите действие: ");

            string input = Console.ReadLine() ?? "";

            switch (input)
            {
                case "1":
                    CreatePassportMenu();
                    break;

                case "2":
                    GetPassports();
                    break;

                case "3":
                    GetPassportById(ReadInt("Введите ID: "));
                    break;

                case "4":
                    ModifyPassport(ReadInt("Введите ID: "));
                    break;

                case "5":
                    GroupPassports();
                    break;

                case "6":
                    DeletePassport(ReadInt("Введите ID: "));
                    break;

                case "7":
                    LoadTestPassports();
                    break;

                case "8":
                    Console.WriteLine("Завершение программы.");
                    return;

                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }


    /// <summary>
    /// Добавляет тестовые данные в программу
    /// </summary>
    static void LoadTestPassports()
    {
        TestData.LoadPassports(_logic);
        TestData.LoadVisasForTestPassports(_logic);
        Console.WriteLine("Готово.");
    }

    // Работа с визами

    /// <summary>
    /// Отображает список виз, привязанных к паспорту, и предоставляет
    /// возможность добавить, открыть, изменить или удалить визу.
    /// </summary>
    /// <param name="passport_id">Идентификатор паспорта.</param>
    static void VisaMenu(int passport_id)
    {
        while (true)
        {
            var passport = _logic.GetPassport(passport_id);

            if (passport == null)
            {
                Console.WriteLine("Паспорт не найден.");
                return;
            }

            var visas = _logic.GetVisas(passport_id);

            Console.Clear();
            Console.WriteLine($"Визиты паспорта {passport.Surname} {passport.GivenNames} (ID {passport_id}):\n");

            if (visas.Count == 0)
            {
                Console.WriteLine("Виз нет.");
            }
            else
            {
                foreach (var visa in visas)
                {
                    Console.WriteLine(
                        $"{visa.Id} - {visa.Country} / {VisaDisplay.TypeText(visa.Type)} / " +
                        $"{VisaDisplay.StatusText(visa.Status)} / с {visa.ValidFrom:d} по {visa.ValidTo:d}"
                    );
                }
            }

            Console.WriteLine("""

            a - Добавить визу
            o - Открыть визу по ID
            e - Назад
            """);

            string input = Console.ReadLine()?.ToLower() ?? "";

            switch (input)
            {
                case "a":
                    CreateVisa(passport_id);
                    break;

                case "o":
                    OpenVisa(passport_id, ReadInt("Введите ID визы: "));
                    break;

                case "e":
                    return;

                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }

    /// <summary>
    /// Отображает подробную информацию о визе по аналогии с карточкой паспорта
    /// и позволяет изменить или удалить её.
    /// </summary>
    /// <param name="passport_id">Идентификатор паспорта.</param>
    /// <param name="visa_id">Идентификатор визы.</param>
    static void OpenVisa(int passport_id, int visa_id)
    {
        var visa = _logic.GetVisa(visa_id);

        if (visa == null || visa.PassportId != passport_id)
        {
            Console.WriteLine("Виза с таким ID не найдена у данного паспорта.");
            return;
        }

        Console.WriteLine($"""

        -------------------------------------------------------
        ID: {visa.Id}
        Страна: {visa.Country}
        Тип: {VisaDisplay.TypeText(visa.Type)}
        Номер: {visa.Number}
        Статус: {VisaDisplay.StatusText(visa.Status)}
        Дата выдачи: {(visa.IssueDate.HasValue ? visa.IssueDate.Value.ToString("d") : "—")}
        Действует с: {visa.ValidFrom:d}
        Действует по: {visa.ValidTo:d}
        -------------------------------------------------------

        """);

        Console.WriteLine("o - Изменить, d - Удалить, e - Выход");

        string input = Console.ReadLine()?.ToLower() ?? "";

        switch (input)
        {
            case "o":
                ModifyVisa(passport_id, visa_id);
                break;

            case "d":
                DeleteVisa(passport_id, visa_id);
                break;

            default:
                break;
        }
    }

    /// <summary>
    /// Запрашивает данные новой визы и добавляет её к паспорту.
    /// </summary>
    /// <param name="passport_id">Идентификатор паспорта.</param>
    static void CreateVisa(int passport_id)
    {
        Console.WriteLine("\nСоздание визы. Для отмены введите пустой номер визы.\n");

        string number = ReadString("Номер визы: ");

        if (string.IsNullOrWhiteSpace(number))
        {
            Console.WriteLine("Создание отменено.");
            return;
        }

        Visa visa = ReadVisa(passport_id, null, number);
        var created = _logic.CreateVisa(visa);

        Console.WriteLine($"\nВиза успешно создана. ID: {created.Id}");
    }

    /// <summary>
    /// Изменяет существующую визу, сохраняя её идентификатор.
    /// </summary>
    /// <param name="passport_id">Идентификатор паспорта.</param>
    /// <param name="visa_id">Идентификатор визы.</param>
    static void ModifyVisa(int passport_id, int visa_id)
    {
        var oldVisa = _logic.GetVisa(visa_id);

        if (oldVisa == null || oldVisa.PassportId != passport_id)
        {
            Console.WriteLine("Виза не найдена.");
            return;
        }

        Visa updated = ReadVisa(passport_id, oldVisa);

        var result = _logic.UpdateVisa(visa_id, updated);

        if (result != null)
            Console.WriteLine("Виза успешно обновлена.");
        else
            Console.WriteLine("Не удалось обновить визу.");
    }

    /// <summary>
    /// Удаляет визу после подтверждения пользователем.
    /// </summary>
    /// <param name="passport_id">Идентификатор паспорта.</param>
    /// <param name="visa_id">Идентификатор визы.</param>
    static void DeleteVisa(int passport_id, int visa_id)
    {
        var visa = _logic.GetVisa(visa_id);

        if (visa == null || visa.PassportId != passport_id)
        {
            Console.WriteLine("Виза не найдена.");
            return;
        }

        Console.Write($"Удалить визу {visa.Number} ({visa.Country})? (y/n): ");

        string input = Console.ReadLine()?.ToLower() ?? "";

        if (input != "y")
        {
            Console.WriteLine("Удаление отменено.");
            return;
        }

        bool result = _logic.DeleteVisa(visa_id);

        Console.WriteLine(result ? "Виза удалена." : "Не удалось удалить визу.");
    }

    /// <summary>
    /// Запрашивает у пользователя данные визы. При редактировании
    /// старые значения предлагаются как значения по умолчанию.
    /// </summary>
    /// <param name="passport_id">Идентификатор паспорта.</param>
    /// <param name="oldVisa">Существующая виза при редактировании.</param>
    /// <param name="knownNumber">Заранее известный номер визы (при создании).</param>
    /// <returns>Объект Visa с введёнными данными.</returns>
    static Visa ReadVisa(int passport_id, Visa? oldVisa = null, string? knownNumber = null)
    {
        Console.WriteLine("Для сохранения старого значения нажмите Enter.\n");

        string country = ReadString("Страна: ", oldVisa?.Country);

        Console.WriteLine("Тип визы:");

        foreach (var type in VisaDisplay.VisaTypeToText)
        {
            Console.WriteLine($"{(int)type.Key} - {type.Value}");
        }

        VisaType visaType;

        while (true)
        {
            string typeInput = ReadString(
                "Тип: ",
                oldVisa != null ? ((int)oldVisa.Type!.Value).ToString() : "0"
            );

            if (int.TryParse(typeInput, out int typeValue) &&
                Enum.IsDefined(typeof(VisaType), typeValue))
            {
                visaType = (VisaType)typeValue;
                break;
            }

            Console.WriteLine("Некорректный тип визы.");
        }

        Console.WriteLine("Статус визы:");

        foreach (var status in VisaDisplay.VisaStatusToText)
        {
            Console.WriteLine($"{(int)status.Key} - {status.Value}");
        }

        VisaStatus visaStatus;

        while (true)
        {
            string statusInput = ReadString(
                "Статус: ",
                oldVisa != null ? ((int)oldVisa.Status).ToString() : "0"
            );

            if (int.TryParse(statusInput, out int statusValue) &&
                Enum.IsDefined(typeof(VisaStatus), statusValue))
            {
                visaStatus = (VisaStatus)statusValue;
                break;
            }

            Console.WriteLine("Некорректный статус визы.");
        }

        string number = knownNumber ?? ReadString("Номер визы: ", oldVisa?.Number);

        DateTime issueDate = ReadDate(
            "Выдана с (дд.мм.гггг): ",
            oldVisa?.IssueDate
        );

        DateTime validFrom = ReadDate(
            "Действует с (дд.мм.гггг): ",
            oldVisa?.ValidFrom
        );

        DateTime validTo = ReadDate(
            "Действует по (дд.мм.гггг): ",
            oldVisa?.ValidTo
        );

        var visa = new Visa(passport_id, country, visaType, visaStatus, number, issueDate, validFrom, validTo);

        return visa;
    }

    /// <summary>
    /// Точка входа в консольное приложение.
    /// Загружает тестовые данные, отображает приветственное сообщение
    /// и запускает главное меню.
    /// </summary>
    /// <param name="args">Аргументы командной строки.</param>
    static void Main(string[] args)
    {
        HelloText();
        Step();
    }
}