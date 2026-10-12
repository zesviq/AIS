using AIS.Core;

Console.WriteLine("""
    Добро пожаловать в систему управления паспортами!
    Выберите действие:
    1. Создать паспорт
    2. Получить список паспортов
    3. Получить паспорт по ID
    4. Удалить паспорт по ID
    5. Выйти
""");

Passport passport = Logic.ParseMRZ_TD3(@"PPUTOERIKSSON<<ANNA<MARIA<<<<<<<<<<<<<<<<<<<", "L898902C36UTO7408122F3404159ZE184226B<<<<<16");

Console.WriteLine($"Тип документа: {DocumentTypes.DocumentTypesToText[passport.Type]}");

// while (true)
// {
//     Console.Write("Введите номер действия: ");
//     var input = Console.ReadLine();

//     // switch (input)
//     // {
//     //     case "1":
//     //         CreatePassport();
//     //         break;
//     //     case "2":
//     //         ListPassports();
//     //         break;
//     //     case "3":
//     //         GetPassportById();
//     //         break;
//     //     case "4":
//     //         DeletePassportById();
//     //         break;
//     //     case "5":
//     //         return;
//     //     default:
//     //         Console.WriteLine("Неверный ввод. Пожалуйста, попробуйте снова.");
//     //         break;
//     // }
// }