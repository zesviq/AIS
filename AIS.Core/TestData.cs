namespace AIS.Core;
/// <summary>
/// Класс для тестовых данных разных типов.
/// </summary>
public class TestData
{
    /// <summary>
    /// Добавляет тестовые данные паспортов.
    /// </summary>
    public static void LoadPassports(Logic _logic)
    {

        List<Passport> testPassports = new List<Passport>
        {
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Ivanov", "Alexey", "4501123456", "RUS", "M", new DateTime(1990, 5, 14), new DateTime(2035, 5, 14), DateTime.Today, "123-456-789 01", "Москва, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Smirnova", "Elena", "4502987654", "RUS", "F", new DateTime(1988, 11, 2), new DateTime(2033, 11, 2), DateTime.Today , "987-654-321 02", "Санкт-Петербург, Россия"),
            new Passport(DocumentTypes.DocumentType.DiplomaticPassport, "RUS", "Sokolov", "Dmitry", "1000456789", "RUS", "M", new DateTime(1975, 3, 21), new DateTime(2028, 3, 21), DateTime.Today , "456-123-789 03", "Екатеринбург, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Kuznetsova", "Anna", "4015654321", "RUS", "F", new DateTime(1995, 7, 19), new DateTime(2040, 7, 19), DateTime.Today , "321-654-987 04", "Новосибирск, Россия"),
            new Passport(DocumentTypes.DocumentType.StatelessPersonPassport, "RUS", "Popov", "Sergey", "2000112233", "RUS", "M", new DateTime(1982, 9, 30), new DateTime(2029, 9, 30), DateTime.Today , "111-222-333 05", "Казань, Россия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "BLR", "Kovalenko", "Maxim", "MP3456789", "BLR", "M", new DateTime(1992, 1, 12), new DateTime(2032, 1, 12), DateTime.Today , "3120192A001PB5", "Минск, Беларусь"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "KAZ", "Nurlanov", "Arman", "N09876543", "KAZ", "M", new DateTime(1989, 4, 25), new DateTime(2034, 4, 25), DateTime.Today , "890425300123", "Алматы, Казахстан"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Morozova", "Olga", "4618778899", "RUS", "F", new DateTime(1999, 12, 5), new DateTime(2044, 12, 5), DateTime.Today , "777-888-999 08", "Краснодар, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "DEU", "Mueller", "Lukas", "C01X00T47", "DEU", "M", new DateTime(1985, 6, 17), new DateTime(2031, 6, 17), DateTime.Today , "850617M4421", "Берлин, Германия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "FRA", "Dubois", "Camille", "19AV45612", "FRA", "F", new DateTime(1993, 8, 23), new DateTime(2033, 8, 23), DateTime.Today , "930875114209", "Париж, Франция"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Volkov", "Artem", "4519334455", "RUS", "M", new DateTime(2001, 2, 14), new DateTime(2046, 2, 14), DateTime.Today , "333-444-555 11", "Самара, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Lebedeva", "Maria", "4514223344", "RUS", "F", new DateTime(1991, 10, 9), new DateTime(2036, 10, 9), DateTime.Today , "222-333-444 12", "Нижний Новгород, Россия"),
            new Passport(DocumentTypes.DocumentType.DiplomaticPassport, "USA", "Smith", "John", "910234567", "USA", "M", new DateTime(1978, 11, 29), new DateTime(2028, 11, 29), DateTime.Today , "555-01-9988", "Нью-Йорк, США"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "GBR", "Taylor", "Emily", "531987654", "GBR", "F", new DateTime(1994, 3, 3), new DateTime(2034, 3, 3), DateTime.Today , "QQ 12 34 56 C", "Лондон, Великобритания"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Kozlov", "Nikita", "4520556677", "RUS", "M", new DateTime(1997, 5, 28), new DateTime(2042, 5, 28), DateTime.Today , "555-666-777 15", "Ростов-на-Дону, Россия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Novikova", "Daria", "4517889900", "RUS", "F", new DateTime(1996, 9, 11), new DateTime(2041, 9, 11), DateTime.Today , "888-999-000 16", "Уфа, Россия"),
            new Passport(DocumentTypes.DocumentType.OfficialPassport, "ARM", "Petrosyan", "Tigran", "AS0123456", "ARM", "M", new DateTime(1984, 7, 7), new DateTime(2029, 7, 7), DateTime.Today , "0707840123", "Ереван, Армения"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ITA", "Rossi", "Giulia", "YA9876543", "ITA", "F", new DateTime(1990, 4, 18), new DateTime(2030, 4, 18), DateTime.Today , "RSSGLI90D58H501Z", "Рим, Италия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Egorov", "Pavel", "4511667788", "RUS", "M", new DateTime(1987, 12, 31), new DateTime(2032, 12, 31), DateTime.Today , "666-777-888 19", "Воронеж, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Zaitseva", "Victoria", "4521990011", "RUS", "F", new DateTime(2003, 8, 15), new DateTime(2048, 8, 15), DateTime.Today , "999-000-111 20", "Сочи, Россия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Fedorov", "Andrey", "4601234567", "RUS", "M", new DateTime(1986, 1, 10), new DateTime(2031, 1, 10), DateTime.Today , "101-202-303 21", "Пермь, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Pavlova", "Irina", "4602345678", "RUS", "F", new DateTime(1992, 2, 20), new DateTime(2037, 2, 20), DateTime.Today , "202-303-404 22", "Волгоград, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "UKR", "Shevchenko", "Andriy", "FT123456", "UKR", "M", new DateTime(1988, 3, 15), new DateTime(2033, 3, 15), DateTime.Today , "8803151234", "Киев, Украина"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "POL", "Kowalski", "Jan", "ABC123456", "POL", "M", new DateTime(1980, 4, 12), new DateTime(2030, 4, 12), DateTime.Today , "80041212345", "Варшава, Польша"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ESP", "Garcia", "Maria", "PA1234567", "ESP", "F", new DateTime(1994, 5, 22), new DateTime(2034, 5, 22), DateTime.Today , "12345678A", "Мадрид, Испания"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Belov", "Mikhail", "4603456789", "RUS", "M", new DateTime(1979, 6, 8), new DateTime(2029, 6, 8), DateTime.Today , "303-404-505 26", "Омск, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Vasilieva", "Sofia", "4604567890", "RUS", "F", new DateTime(2000, 7, 17), new DateTime(2045, 7, 17), DateTime.Today , "404-505-606 27", "Томск, Россия"),
            new Passport(DocumentTypes.DocumentType.OfficialPassport, "CHN", "Wang", "Wei", "E12345678", "CHN", "M", new DateTime(1985, 8, 19), new DateTime(2030, 8, 19), DateTime.Today , "110105198508190011", "Пекин, Китай"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "JPN", "Tanaka", "Yuki", "TR1234567", "JPN", "F", new DateTime(1996, 9, 25), new DateTime(2031, 9, 25), DateTime.Today , "960925123456", "Токио, Япония"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "KOR", "Kim", "Minjun", "M12345678", "KOR", "M", new DateTime(1993, 10, 13), new DateTime(2033, 10, 13), DateTime.Today , "9310131234567", "Сеул, Южная Корея"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Gusev", "Roman", "4605678901", "RUS", "M", new DateTime(1983, 11, 4), new DateTime(2033, 11, 4), DateTime.Today , "505-606-707 31", "Челябинск, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Makarova", "Alina", "4606789012", "RUS", "F", new DateTime(1998, 12, 9), new DateTime(2043, 12, 9), DateTime.Today , "606-707-808 32", "Красноярск, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "CAN", "Wilson", "James", "AB123456", "CAN", "M", new DateTime(1987, 1, 16), new DateTime(2032, 1, 16), DateTime.Today , "123456789", "Торонто, Канада"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "AUS", "Brown", "Charlotte", "N1234567", "AUS", "F", new DateTime(1991, 2, 27), new DateTime(2031, 2, 27), DateTime.Today , "12345678901", "Сидней, Австралия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "TUR", "Yilmaz", "Mehmet", "U12345678", "TUR", "M", new DateTime(1989, 3, 6), new DateTime(2034, 3, 6), DateTime.Today , "12345678901", "Стамбул, Турция"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Orlov", "Denis", "4607890123", "RUS", "M", new DateTime(1995, 4, 14), new DateTime(2040, 4, 14), DateTime.Today , "707-808-909 36", "Тюмень, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Nikolaeva", "Polina", "4608901234", "RUS", "F", new DateTime(2002, 5, 21), new DateTime(2047, 5, 21), DateTime.Today , "808-909-101 37", "Иркутск, Россия"),
            new Passport(DocumentTypes.DocumentType.DiplomaticPassport, "DEU", "Schmidt", "Thomas", "C02Y11K83", "DEU", "M", new DateTime(1976, 6, 30), new DateTime(2028, 6, 30), DateTime.Today , "760630M1234", "Гамбург, Германия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "FRA", "Martin", "Sophie", "20BC56789", "FRA", "F", new DateTime(1997, 7, 12), new DateTime(2037, 7, 12), DateTime.Today , "970712123456", "Лион, Франция"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ITA", "Ferrari", "Marco", "YA1234567", "ITA", "M", new DateTime(1984, 8, 24), new DateTime(2034, 8, 24), DateTime.Today , "FRRMRC84M24H501A", "Милан, Италия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Semenov", "Kirill", "4610012345", "RUS", "M", new DateTime(1990, 9, 3), new DateTime(2035, 9, 3), DateTime.Today , "909-101-202 41", "Ижевск, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Antonova", "Ekaterina", "4611123456", "RUS", "F", new DateTime(1993, 10, 18), new DateTime(2038, 10, 18), DateTime.Today , "101-202-303 42", "Барнаул, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "IND", "Sharma", "Rahul", "P1234567", "IND", "M", new DateTime(1992, 11, 11), new DateTime(2032, 11, 11), DateTime.Today , "921111123456", "Нью-Дели, Индия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "BRA", "Silva", "Ana", "FG123456", "BRA", "F", new DateTime(1995, 12, 22), new DateTime(2035, 12, 22), DateTime.Today , "12345678901", "Сан-Паулу, Бразилия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "MEX", "Hernandez", "Carlos", "G12345678", "MEX", "M", new DateTime(1986, 1, 7), new DateTime(2031, 1, 7), DateTime.Today , "HEHC860107HDFRRR01", "Мехико, Мексика"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Grigoriev", "Oleg", "4612234567", "RUS", "M", new DateTime(1978, 2, 13), new DateTime(2028, 2, 13), DateTime.Today , "202-303-404 46", "Калининград, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Frolova", "Yulia", "4613345678", "RUS", "F", new DateTime(1989, 3, 29), new DateTime(2034, 3, 29), DateTime.Today , "303-404-505 47", "Тула, Россия"),
            new Passport(DocumentTypes.DocumentType.OfficialPassport, "KAZ", "Akhmetov", "Dias", "N12345678", "KAZ", "M", new DateTime(1981, 4, 5), new DateTime(2031, 4, 5), DateTime.Today , "810405300456", "Астана, Казахстан"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "BLR", "Ivanova", "Alena", "MP9876543", "BLR", "F", new DateTime(1994, 5, 16), new DateTime(2034, 5, 16), DateTime.Today , "940516A123PB7", "Гомель, Беларусь"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ARM", "Sargsyan", "Aram", "AM7654321", "ARM", "M", new DateTime(1987, 6, 27), new DateTime(2032, 6, 27), DateTime.Today , "8706271234", "Гюмри, Армения"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Danilov", "Vladislav", "4614456789", "RUS", "M", new DateTime(2000, 7, 8), new DateTime(2045, 7, 8), DateTime.Today , "404-505-606 51", "Кемерово, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Tarasova", "Anastasia", "4615567890", "RUS", "F", new DateTime(1996, 8, 19), new DateTime(2041, 8, 19), DateTime.Today , "505-606-707 52", "Ярославль, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "NLD", "Jansen", "Daan", "NX1234567", "NLD", "M", new DateTime(1991, 9, 14), new DateTime(2031, 9, 14), DateTime.Today , "123456789", "Амстердам, Нидерланды"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "SWE", "Andersson", "Elsa", "AA123456", "SWE", "F", new DateTime(1998, 10, 26), new DateTime(2033, 10, 26), DateTime.Today , "9810261234", "Стокгольм, Швеция"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "NOR", "Hansen", "Oliver", "NO1234567", "NOR", "M", new DateTime(1988, 11, 17), new DateTime(2033, 11, 17), DateTime.Today , "17118812345", "Осло, Норвегия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Karpov", "Ilya", "4616678901", "RUS", "M", new DateTime(1985, 12, 2), new DateTime(2035, 12, 2), DateTime.Today , "606-707-808 56", "Саратов, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Belova", "Kristina", "4617789012", "RUS", "F", new DateTime(1997, 1, 23), new DateTime(2042, 1, 23), DateTime.Today , "707-808-909 57", "Липецк, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "CZE", "Novak", "Jakub", "CZ1234567", "CZE", "M", new DateTime(1990, 2, 8), new DateTime(2030, 2, 8), DateTime.Today , "9002081234", "Прага, Чехия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "AUT", "Weber", "Anna", "AT1234567", "AUT", "F", new DateTime(1993, 3, 19), new DateTime(2033, 3, 19), DateTime.Today , "9303191234", "Вена, Австрия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "CHE", "Fischer", "Lukas", "CH1234567", "CHE", "M", new DateTime(1982, 4, 28), new DateTime(2032, 4, 28), DateTime.Today , "8204281234", "Цюрих, Швейцария"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Medvedev", "Anton", "4618890123", "RUS", "M", new DateTime(1994, 5, 9), new DateTime(2039, 5, 9), DateTime.Today , "808-909-101 61", "Белгород, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Kiseleva", "Veronika", "4619901234", "RUS", "F", new DateTime(2001, 6, 15), new DateTime(2046, 6, 15), DateTime.Today , "909-101-202 62", "Курск, Россия"),
            new Passport(DocumentTypes.DocumentType.DiplomaticPassport, "GBR", "Johnson", "William", "542987321", "GBR", "M", new DateTime(1974, 7, 20), new DateTime(2029, 7, 20), DateTime.Today , "QQ 98 76 54 D", "Манчестер, Великобритания"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "USA", "Johnson", "Olivia", "920345678", "USA", "F", new DateTime(1999, 8, 31), new DateTime(2029, 8, 31), DateTime.Today , "555-02-8877", "Лос-Анджелес, США"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "GRC", "Papadopoulos", "Nikos", "GR1234567", "GRC", "M", new DateTime(1986, 9, 12), new DateTime(2031, 9, 12), DateTime.Today , "86091212345", "Афины, Греция"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Zakharov", "Timur", "4620012345", "RUS", "M", new DateTime(1992, 10, 4), new DateTime(2037, 10, 4), DateTime.Today , "101-202-303 66", "Владивосток, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Romanova", "Diana", "4621123456", "RUS", "F", new DateTime(1995, 11, 21), new DateTime(2040, 11, 21), DateTime.Today , "202-303-404 67", "Хабаровск, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ISR", "Cohen", "David", "IL1234567", "ISR", "M", new DateTime(1983, 12, 10), new DateTime(2033, 12, 10), DateTime.Today , "123456789", "Тель-Авив, Израиль"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "PRT", "Santos", "Ines", "P12345678", "PRT", "F", new DateTime(1997, 1, 5), new DateTime(2037, 1, 5), DateTime.Today , "97010512345", "Лиссабон, Португалия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "IRL", "Murphy", "Sean", "IR1234567", "IRL", "M", new DateTime(1990, 2, 16), new DateTime(2030, 2, 16), DateTime.Today , "90021612345", "Дублин, Ирландия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Stepanov", "Evgeny", "4622234567", "RUS", "M", new DateTime(1981, 3, 7), new DateTime(2031, 3, 7), DateTime.Today , "303-404-505 71", "Чебоксары, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Mikhailova", "Vera", "4623345678", "RUS", "F", new DateTime(1987, 4, 22), new DateTime(2032, 4, 22), DateTime.Today , "404-505-606 72", "Рязань, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "FIN", "Korhonen", "Mikko", "FI1234567", "FIN", "M", new DateTime(1993, 5, 13), new DateTime(2033, 5, 13), DateTime.Today , "93051312345", "Хельсинки, Финляндия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "DNK", "Nielsen", "Freja", "DK1234567", "DNK", "F", new DateTime(1996, 6, 24), new DateTime(2031, 6, 24), DateTime.Today , "96062412345", "Копенгаген, Дания"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "BEL", "Peeters", "Louis", "BE1234567", "BEL", "M", new DateTime(1989, 7, 11), new DateTime(2034, 7, 11), DateTime.Today , "89071112345", "Брюссель, Бельгия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Vlasov", "Maxim", "4624456789", "RUS", "M", new DateTime(1998, 8, 2), new DateTime(2043, 8, 2), DateTime.Today , "505-606-707 76", "Пенза, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Golubeva", "Alisa", "4625567890", "RUS", "F", new DateTime(2004, 9, 18), new DateTime(2049, 9, 18), DateTime.Today , "606-707-808 77", "Ставрополь, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ROU", "Popescu", "Andrei", "RO1234567", "ROU", "M", new DateTime(1988, 10, 6), new DateTime(2033, 10, 6), DateTime.Today , "1881006123456", "Бухарест, Румыния"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "BGR", "Ivanov", "Mila", "BG1234567", "BGR", "F", new DateTime(1994, 11, 27), new DateTime(2034, 11, 27), DateTime.Today , "9411271234", "София, Болгария"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "HRV", "Horvat", "Marko", "HR1234567", "HRV", "M", new DateTime(1980, 12, 14), new DateTime(2030, 12, 14), DateTime.Today , "80121412345", "Загреб, Хорватия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Kudryavtsev", "Nikolay", "4626678901", "RUS", "M", new DateTime(1977, 1, 26), new DateTime(2027, 1, 26), DateTime.Today , "707-808-909 81", "Вологда, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Solovyova", "Margarita", "4627789012", "RUS", "F", new DateTime(1991, 2, 11), new DateTime(2036, 2, 11), DateTime.Today , "808-909-101 82", "Иваново, Россия"),
            new Passport(DocumentTypes.DocumentType.OfficialPassport, "JPN", "Suzuki", "Haruto", "TR7654321", "JPN", "M", new DateTime(1979, 3, 23), new DateTime(2029, 3, 23), DateTime.Today , "790323123456", "Осака, Япония"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "KOR", "Park", "Soyeon", "M87654321", "KOR", "F", new DateTime(1998, 4, 17), new DateTime(2033, 4, 17), DateTime.Today , "9804172345678", "Пусан, Южная Корея"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "CHN", "Li", "Jian", "E87654321", "CHN", "M", new DateTime(1984, 5, 29), new DateTime(2034, 5, 29), DateTime.Today , "110101198405290012", "Шанхай, Китай"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Borisov", "Vadim", "4628890123", "RUS", "M", new DateTime(1993, 6, 3), new DateTime(2038, 6, 3), DateTime.Today , "909-101-202 86", "Архангельск, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Voronina", "Lidia", "4629901234", "RUS", "F", new DateTime(1986, 7, 16), new DateTime(2031, 7, 16), DateTime.Today , "101-202-303 87", "Мурманск, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "NZL", "Wilson", "Jack", "NZ1234567", "NZL", "M", new DateTime(1995, 8, 28), new DateTime(2035, 8, 28), DateTime.Today , "95082812345", "Окленд, Новая Зеландия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ZAF", "Nkosi", "Thabo", "ZA1234567", "ZAF", "M", new DateTime(1987, 9, 9), new DateTime(2032, 9, 9), DateTime.Today , "8709091234567", "Кейптаун, ЮАР"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ARG", "Fernandez", "Lucia", "AR1234567", "ARG", "F", new DateTime(1992, 10, 20), new DateTime(2032, 10, 20), DateTime.Today , "92102012345", "Буэнос-Айрес, Аргентина")
        };

        foreach (var item in testPassports)
        {
            _logic.CreatePassport(item);
        }

    }
}