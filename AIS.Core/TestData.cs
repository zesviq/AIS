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
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Ivanov", "Alexey", "4501123456", "RUS", "M", new DateTime(1990, 5, 14), DateTime.Today, new DateTime(2035, 5, 14), "123-456-789 01", "Москва, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Smirnova", "Elena", "4502987654", "RUS", "F", new DateTime(1988, 11, 2), DateTime.Today, new DateTime(2033, 11, 2), "987-654-321 02", "Санкт-Петербург, Россия"),
            new Passport(DocumentTypes.DocumentType.DiplomaticPassport, "RUS", "Sokolov", "Dmitry", "1000456789", "RUS", "M", new DateTime(1975, 3, 21), DateTime.Today, new DateTime(2028, 3, 21), "456-123-789 03", "Екатеринбург, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Kuznetsova", "Anna", "4015654321", "RUS", "F", new DateTime(1995, 7, 19), DateTime.Today, new DateTime(2040, 7, 19), "321-654-987 04", "Новосибирск, Россия"),
            new Passport(DocumentTypes.DocumentType.StatelessPersonPassport, "RUS", "Popov", "Sergey", "2000112233", "RUS", "M", new DateTime(1982, 9, 30), DateTime.Today, new DateTime(2029, 9, 30), "111-222-333 05", "Казань, Россия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "BLR", "Kovalenko", "Maxim", "MP3456789", "BLR", "M", new DateTime(1992, 1, 12), DateTime.Today, new DateTime(2032, 1, 12), "3120192A001PB5", "Минск, Беларусь"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "KAZ", "Nurlanov", "Arman", "N09876543", "KAZ", "M", new DateTime(1989, 4, 25), DateTime.Today, new DateTime(2034, 4, 25), "890425300123", "Алматы, Казахстан"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Morozova", "Olga", "4618778899", "RUS", "F", new DateTime(1999, 12, 5), DateTime.Today, new DateTime(2044, 12, 5), "777-888-999 08", "Краснодар, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "DEU", "Mueller", "Lukas", "C01X00T47", "DEU", "M", new DateTime(1985, 6, 17), DateTime.Today, new DateTime(2031, 6, 17), "850617M4421", "Берлин, Германия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "FRA", "Dubois", "Camille", "19AV45612", "FRA", "F", new DateTime(1993, 8, 23), DateTime.Today, new DateTime(2033, 8, 23), "930875114209", "Париж, Франция"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Volkov", "Artem", "4519334455", "RUS", "M", new DateTime(2001, 2, 14), DateTime.Today, new DateTime(2046, 2, 14), "333-444-555 11", "Самара, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Lebedeva", "Maria", "4514223344", "RUS", "F", new DateTime(1991, 10, 9), DateTime.Today, new DateTime(2036, 10, 9), "222-333-444 12", "Нижний Новгород, Россия"),
            new Passport(DocumentTypes.DocumentType.DiplomaticPassport, "USA", "Smith", "John", "910234567", "USA", "M", new DateTime(1978, 11, 29), DateTime.Today, new DateTime(2028, 11, 29), "555-01-9988", "Нью-Йорк, США"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "GBR", "Taylor", "Emily", "531987654", "GBR", "F", new DateTime(1994, 3, 3), DateTime.Today, new DateTime(2034, 3, 3), "QQ 12 34 56 C", "Лондон, Великобритания"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Kozlov", "Nikita", "4520556677", "RUS", "M", new DateTime(1997, 5, 28), DateTime.Today, new DateTime(2042, 5, 28), "555-666-777 15", "Ростов-на-Дону, Россия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Novikova", "Daria", "4517889900", "RUS", "F", new DateTime(1996, 9, 11), DateTime.Today, new DateTime(2041, 9, 11), "888-999-000 16", "Уфа, Россия"),
            new Passport(DocumentTypes.DocumentType.OfficialPassport, "ARM", "Petrosyan", "Tigran", "AS0123456", "ARM", "M", new DateTime(1984, 7, 7), DateTime.Today, new DateTime(2029, 7, 7), "0707840123", "Ереван, Армения"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ITA", "Rossi", "Giulia", "YA9876543", "ITA", "F", new DateTime(1990, 4, 18), DateTime.Today, new DateTime(2030, 4, 18), "RSSGLI90D58H501Z", "Рим, Италия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Egorov", "Pavel", "4511667788", "RUS", "M", new DateTime(1987, 12, 31), DateTime.Today, new DateTime(2032, 12, 31), "666-777-888 19", "Воронеж, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Zaitseva", "Victoria", "4521990011", "RUS", "F", new DateTime(2003, 8, 15), DateTime.Today, new DateTime(2048, 8, 15), "999-000-111 20", "Сочи, Россия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Fedorov", "Andrey", "4601234567", "RUS", "M", new DateTime(1986, 1, 10), DateTime.Today, new DateTime(2031, 1, 10), "101-202-303 21", "Пермь, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Pavlova", "Irina", "4602345678", "RUS", "F", new DateTime(1992, 2, 20), DateTime.Today, new DateTime(2037, 2, 20), "202-303-404 22", "Волгоград, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "UKR", "Shevchenko", "Andriy", "FT123456", "UKR", "M", new DateTime(1988, 3, 15), DateTime.Today, new DateTime(2033, 3, 15), "8803151234", "Киев, Украина"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "POL", "Kowalski", "Jan", "ABC123456", "POL", "M", new DateTime(1980, 4, 12), DateTime.Today, new DateTime(2030, 4, 12), "80041212345", "Варшава, Польша"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ESP", "Garcia", "Maria", "PA1234567", "ESP", "F", new DateTime(1994, 5, 22), DateTime.Today, new DateTime(2034, 5, 22), "12345678A", "Мадрид, Испания"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Belov", "Mikhail", "4603456789", "RUS", "M", new DateTime(1979, 6, 8), DateTime.Today, new DateTime(2029, 6, 8), "303-404-505 26", "Омск, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Vasilieva", "Sofia", "4604567890", "RUS", "F", new DateTime(2000, 7, 17), DateTime.Today, new DateTime(2045, 7, 17), "404-505-606 27", "Томск, Россия"),
            new Passport(DocumentTypes.DocumentType.OfficialPassport, "CHN", "Wang", "Wei", "E12345678", "CHN", "M", new DateTime(1985, 8, 19), DateTime.Today, new DateTime(2030, 8, 19), "110105198508190011", "Пекин, Китай"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "JPN", "Tanaka", "Yuki", "TR1234567", "JPN", "F", new DateTime(1996, 9, 25), DateTime.Today, new DateTime(2031, 9, 25), "960925123456", "Токио, Япония"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "KOR", "Kim", "Minjun", "M12345678", "KOR", "M", new DateTime(1993, 10, 13), DateTime.Today, new DateTime(2033, 10, 13), "9310131234567", "Сеул, Южная Корея"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Gusev", "Roman", "4605678901", "RUS", "M", new DateTime(1983, 11, 4), DateTime.Today, new DateTime(2033, 11, 4), "505-606-707 31", "Челябинск, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Makarova", "Alina", "4606789012", "RUS", "F", new DateTime(1998, 12, 9), DateTime.Today, new DateTime(2043, 12, 9), "606-707-808 32", "Красноярск, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "CAN", "Wilson", "James", "AB123456", "CAN", "M", new DateTime(1987, 1, 16), DateTime.Today, new DateTime(2032, 1, 16), "123456789", "Торонто, Канада"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "AUS", "Brown", "Charlotte", "N1234567", "AUS", "F", new DateTime(1991, 2, 27), DateTime.Today, new DateTime(2031, 2, 27), "12345678901", "Сидней, Австралия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "TUR", "Yilmaz", "Mehmet", "U12345678", "TUR", "M", new DateTime(1989, 3, 6), DateTime.Today, new DateTime(2034, 3, 6), "12345678901", "Стамбул, Турция"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Orlov", "Denis", "4607890123", "RUS", "M", new DateTime(1995, 4, 14), DateTime.Today, new DateTime(2040, 4, 14), "707-808-909 36", "Тюмень, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Nikolaeva", "Polina", "4608901234", "RUS", "F", new DateTime(2002, 5, 21), DateTime.Today, new DateTime(2047, 5, 21), "808-909-101 37", "Иркутск, Россия"),
            new Passport(DocumentTypes.DocumentType.DiplomaticPassport, "DEU", "Schmidt", "Thomas", "C02Y11K83", "DEU", "M", new DateTime(1976, 6, 30), DateTime.Today, new DateTime(2028, 6, 30), "760630M1234", "Гамбург, Германия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "FRA", "Martin", "Sophie", "20BC56789", "FRA", "F", new DateTime(1997, 7, 12), DateTime.Today, new DateTime(2037, 7, 12), "970712123456", "Лион, Франция"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ITA", "Ferrari", "Marco", "YA1234567", "ITA", "M", new DateTime(1984, 8, 24), DateTime.Today, new DateTime(2034, 8, 24), "FRRMRC84M24H501A", "Милан, Италия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Semenov", "Kirill", "4610012345", "RUS", "M", new DateTime(1990, 9, 3), DateTime.Today, new DateTime(2035, 9, 3), "909-101-202 41", "Ижевск, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Antonova", "Ekaterina", "4611123456", "RUS", "F", new DateTime(1993, 10, 18), DateTime.Today, new DateTime(2038, 10, 18), "101-202-303 42", "Барнаул, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "IND", "Sharma", "Rahul", "P1234567", "IND", "M", new DateTime(1992, 11, 11), DateTime.Today, new DateTime(2032, 11, 11), "921111123456", "Нью-Дели, Индия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "BRA", "Silva", "Ana", "FG123456", "BRA", "F", new DateTime(1995, 12, 22), DateTime.Today, new DateTime(2035, 12, 22), "12345678901", "Сан-Паулу, Бразилия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "MEX", "Hernandez", "Carlos", "G12345678", "MEX", "M", new DateTime(1986, 1, 7), DateTime.Today, new DateTime(2031, 1, 7), "HEHC860107HDFRRR01", "Мехико, Мексика"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Grigoriev", "Oleg", "4612234567", "RUS", "M", new DateTime(1978, 2, 13), DateTime.Today, new DateTime(2028, 2, 13), "202-303-404 46", "Калининград, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Frolova", "Yulia", "4613345678", "RUS", "F", new DateTime(1989, 3, 29), DateTime.Today, new DateTime(2034, 3, 29), "303-404-505 47", "Тула, Россия"),
            new Passport(DocumentTypes.DocumentType.OfficialPassport, "KAZ", "Akhmetov", "Dias", "N12345678", "KAZ", "M", new DateTime(1981, 4, 5), DateTime.Today, new DateTime(2031, 4, 5), "810405300456", "Астана, Казахстан"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "BLR", "Ivanova", "Alena", "MP9876543", "BLR", "F", new DateTime(1994, 5, 16), DateTime.Today, new DateTime(2034, 5, 16), "940516A123PB7", "Гомель, Беларусь"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ARM", "Sargsyan", "Aram", "AM7654321", "ARM", "M", new DateTime(1987, 6, 27), DateTime.Today, new DateTime(2032, 6, 27), "8706271234", "Гюмри, Армения"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Danilov", "Vladislav", "4614456789", "RUS", "M", new DateTime(2000, 7, 8), DateTime.Today, new DateTime(2045, 7, 8), "404-505-606 51", "Кемерово, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Tarasova", "Anastasia", "4615567890", "RUS", "F", new DateTime(1996, 8, 19), DateTime.Today, new DateTime(2041, 8, 19), "505-606-707 52", "Ярославль, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "NLD", "Jansen", "Daan", "NX1234567", "NLD", "M", new DateTime(1991, 9, 14), DateTime.Today, new DateTime(2031, 9, 14), "123456789", "Амстердам, Нидерланды"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "SWE", "Andersson", "Elsa", "AA123456", "SWE", "F", new DateTime(1998, 10, 26), DateTime.Today, new DateTime(2033, 10, 26), "9810261234", "Стокгольм, Швеция"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "NOR", "Hansen", "Oliver", "NO1234567", "NOR", "M", new DateTime(1988, 11, 17), DateTime.Today, new DateTime(2033, 11, 17), "17118812345", "Осло, Норвегия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Karpov", "Ilya", "4616678901", "RUS", "M", new DateTime(1985, 12, 2), DateTime.Today, new DateTime(2035, 12, 2), "606-707-808 56", "Саратов, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Belova", "Kristina", "4617789012", "RUS", "F", new DateTime(1997, 1, 23), DateTime.Today, new DateTime(2042, 1, 23), "707-808-909 57", "Липецк, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "CZE", "Novak", "Jakub", "CZ1234567", "CZE", "M", new DateTime(1990, 2, 8), DateTime.Today, new DateTime(2030, 2, 8), "9002081234", "Прага, Чехия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "AUT", "Weber", "Anna", "AT1234567", "AUT", "F", new DateTime(1993, 3, 19), DateTime.Today, new DateTime(2033, 3, 19), "9303191234", "Вена, Австрия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "CHE", "Fischer", "Lukas", "CH1234567", "CHE", "M", new DateTime(1982, 4, 28), DateTime.Today, new DateTime(2032, 4, 28), "8204281234", "Цюрих, Швейцария"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Medvedev", "Anton", "4618890123", "RUS", "M", new DateTime(1994, 5, 9), DateTime.Today, new DateTime(2039, 5, 9), "808-909-101 61", "Белгород, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Kiseleva", "Veronika", "4619901234", "RUS", "F", new DateTime(2001, 6, 15), DateTime.Today, new DateTime(2046, 6, 15), "909-101-202 62", "Курск, Россия"),
            new Passport(DocumentTypes.DocumentType.DiplomaticPassport, "GBR", "Johnson", "William", "542987321", "GBR", "M", new DateTime(1974, 7, 20), DateTime.Today, new DateTime(2029, 7, 20), "QQ 98 76 54 D", "Манчестер, Великобритания"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "USA", "Johnson", "Olivia", "920345678", "USA", "F", new DateTime(1999, 8, 31), DateTime.Today, new DateTime(2029, 8, 31), "555-02-8877", "Лос-Анджелес, США"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "GRC", "Papadopoulos", "Nikos", "GR1234567", "GRC", "M", new DateTime(1986, 9, 12), DateTime.Today, new DateTime(2031, 9, 12), "86091212345", "Афины, Греция"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Zakharov", "Timur", "4620012345", "RUS", "M", new DateTime(1992, 10, 4), DateTime.Today, new DateTime(2037, 10, 4), "101-202-303 66", "Владивосток, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Romanova", "Diana", "4621123456", "RUS", "F", new DateTime(1995, 11, 21), DateTime.Today, new DateTime(2040, 11, 21), "202-303-404 67", "Хабаровск, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ISR", "Cohen", "David", "IL1234567", "ISR", "M", new DateTime(1983, 12, 10), DateTime.Today, new DateTime(2033, 12, 10), "123456789", "Тель-Авив, Израиль"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "PRT", "Santos", "Ines", "P12345678", "PRT", "F", new DateTime(1997, 1, 5), DateTime.Today, new DateTime(2037, 1, 5), "97010512345", "Лиссабон, Португалия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "IRL", "Murphy", "Sean", "IR1234567", "IRL", "M", new DateTime(1990, 2, 16), DateTime.Today, new DateTime(2030, 2, 16), "90021612345", "Дублин, Ирландия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Stepanov", "Evgeny", "4622234567", "RUS", "M", new DateTime(1981, 3, 7), DateTime.Today, new DateTime(2031, 3, 7), "303-404-505 71", "Чебоксары, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Mikhailova", "Vera", "4623345678", "RUS", "F", new DateTime(1987, 4, 22), DateTime.Today, new DateTime(2032, 4, 22), "404-505-606 72", "Рязань, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "FIN", "Korhonen", "Mikko", "FI1234567", "FIN", "M", new DateTime(1993, 5, 13), DateTime.Today, new DateTime(2033, 5, 13), "93051312345", "Хельсинки, Финляндия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "DNK", "Nielsen", "Freja", "DK1234567", "DNK", "F", new DateTime(1996, 6, 24), DateTime.Today, new DateTime(2031, 6, 24), "96062412345", "Копенгаген, Дания"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "BEL", "Peeters", "Louis", "BE1234567", "BEL", "M", new DateTime(1989, 7, 11), DateTime.Today, new DateTime(2034, 7, 11), "89071112345", "Брюссель, Бельгия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Vlasov", "Maxim", "4624456789", "RUS", "M", new DateTime(1998, 8, 2), DateTime.Today, new DateTime(2043, 8, 2), "505-606-707 76", "Пенза, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Golubeva", "Alisa", "4625567890", "RUS", "F", new DateTime(2004, 9, 18), DateTime.Today, new DateTime(2049, 9, 18), "606-707-808 77", "Ставрополь, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ROU", "Popescu", "Andrei", "RO1234567", "ROU", "M", new DateTime(1988, 10, 6), DateTime.Today, new DateTime(2033, 10, 6), "1881006123456", "Бухарест, Румыния"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "BGR", "Ivanov", "Mila", "BG1234567", "BGR", "F", new DateTime(1994, 11, 27), DateTime.Today, new DateTime(2034, 11, 27), "9411271234", "София, Болгария"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "HRV", "Horvat", "Marko", "HR1234567", "HRV", "M", new DateTime(1980, 12, 14), DateTime.Today, new DateTime(2030, 12, 14), "80121412345", "Загреб, Хорватия"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Kudryavtsev", "Nikolay", "4626678901", "RUS", "M", new DateTime(1977, 1, 26), DateTime.Today, new DateTime(2027, 1, 26), "707-808-909 81", "Вологда, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Solovyova", "Margarita", "4627789012", "RUS", "F", new DateTime(1991, 2, 11), DateTime.Today, new DateTime(2036, 2, 11), "808-909-101 82", "Иваново, Россия"),
            new Passport(DocumentTypes.DocumentType.OfficialPassport, "JPN", "Suzuki", "Haruto", "TR7654321", "JPN", "M", new DateTime(1979, 3, 23), DateTime.Today, new DateTime(2029, 3, 23), "790323123456", "Осака, Япония"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "KOR", "Park", "Soyeon", "M87654321", "KOR", "F", new DateTime(1998, 4, 17), DateTime.Today, new DateTime(2033, 4, 17), "9804172345678", "Пусан, Южная Корея"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "CHN", "Li", "Jian", "E87654321", "CHN", "M", new DateTime(1984, 5, 29), DateTime.Today, new DateTime(2034, 5, 29), "110101198405290012", "Шанхай, Китай"),

            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Borisov", "Vadim", "4628890123", "RUS", "M", new DateTime(1993, 6, 3), DateTime.Today, new DateTime(2038, 6, 3), "909-101-202 86", "Архангельск, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "RUS", "Voronina", "Lidia", "4629901234", "RUS", "F", new DateTime(1986, 7, 16), DateTime.Today, new DateTime(2031, 7, 16), "101-202-303 87", "Мурманск, Россия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "NZL", "Wilson", "Jack", "NZ1234567", "NZL", "M", new DateTime(1995, 8, 28), DateTime.Today, new DateTime(2035, 8, 28), "95082812345", "Окленд, Новая Зеландия"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ZAF", "Nkosi", "Thabo", "ZA1234567", "ZAF", "M", new DateTime(1987, 9, 9), DateTime.Today, new DateTime(2032, 9, 9), "8709091234567", "Кейптаун, ЮАР"),
            new Passport(DocumentTypes.DocumentType.NationalPassport, "ARG", "Fernandez", "Lucia", "AR1234567", "ARG", "F", new DateTime(1992, 10, 20), DateTime.Today, new DateTime(2032, 10, 20), "92102012345", "Буэнос-Айрес, Аргентина")
        };

        foreach (var item in testPassports)
        {
            _logic.CreatePassport(item);
        }

    }

    public static void LoadVisasForTestPassports(Logic _logic)
    {
        List<Visa> testVisas = new List<Visa>
        {
            // --- Ivanov Alexey (RUS, id=0) — 3 визы ---
            new Visa(0, "DEU", VisaType.Tourist, VisaStatus.Active, "DE-2024-001", new DateTime(2024, 3, 1), new DateTime(2024, 3, 1), new DateTime(2024, 9, 1)),
            new Visa(0, "FRA", VisaType.Business, VisaStatus.Active, "FR-2024-002", new DateTime(2024, 4, 10), new DateTime(2024, 4, 15), new DateTime(2024, 10, 15)),
            new Visa(0, "ITA", VisaType.Tourist, VisaStatus.Expired, "IT-2022-003", new DateTime(2022, 6, 1), new DateTime(2022, 6, 1), new DateTime(2022, 8, 30)),

            // --- Smirnova Elena (RUS, id=1) — 2 визы ---
            new Visa(1, "ESP", VisaType.Tourist, VisaStatus.Active, "ES-2024-004", new DateTime(2024, 2, 20), new DateTime(2024, 5, 1), new DateTime(2024, 11, 1)),
            new Visa(1, "GRC", VisaType.Tourist, VisaStatus.Active, "GR-2024-005", new DateTime(2024, 5, 5), new DateTime(2024, 6, 1), new DateTime(2024, 9, 1)),

            // --- Sokolov Dmitry (RUS, дипломатический, id=2) — 3 визы ---
            new Visa(2, "CHN", VisaType.Diplomatic, VisaStatus.Active, "CN-2024-006", new DateTime(2024, 1, 15), new DateTime(2024, 2, 1), new DateTime(2025, 2, 1)),
            new Visa(2, "IND", VisaType.Diplomatic, VisaStatus.Active, "IN-2024-007", new DateTime(2024, 3, 20), new DateTime(2024, 4, 1), new DateTime(2025, 4, 1)),
            new Visa(2, "BRA", VisaType.Diplomatic, VisaStatus.Cancelled, "BR-2023-008", new DateTime(2023, 7, 1), new DateTime(2023, 8, 1), new DateTime(2024, 8, 1)),

            // --- Kuznetsova Anna (RUS, id=3) — 2 визы ---
            new Visa(3, "TUR", VisaType.Tourist, VisaStatus.Active, "TR-2024-009", new DateTime(2024, 4, 1), new DateTime(2024, 5, 1), new DateTime(2024, 8, 1)),
            new Visa(3, "EGY", VisaType.Tourist, VisaStatus.Active, "EG-2024-010", new DateTime(2024, 6, 10), new DateTime(2024, 7, 1), new DateTime(2024, 10, 1)),

            // --- Popov Sergey (RUS, ЛБГ, id=4) — 2 визы ---
            new Visa(4, "POL", VisaType.Transit, VisaStatus.Active, "PL-2024-011", new DateTime(2024, 2, 1), new DateTime(2024, 2, 10), new DateTime(2024, 3, 10)),
            new Visa(4, "CZE", VisaType.Transit, VisaStatus.Expired, "CZ-2023-012", new DateTime(2023, 5, 1), new DateTime(2023, 5, 15), new DateTime(2023, 6, 15)),

            // --- Kovalenko Maxim (BLR, id=5) — 2 визы ---
            new Visa(5, "LTU", VisaType.Business, VisaStatus.Active, "LT-2024-013", new DateTime(2024, 3, 15), new DateTime(2024, 4, 1), new DateTime(2024, 12, 1)),
            new Visa(5, "LVA", VisaType.Tourist, VisaStatus.Active, "LV-2024-014", new DateTime(2024, 4, 5), new DateTime(2024, 5, 1), new DateTime(2024, 9, 1)),

            // --- Nurlanov Arman (KAZ, id=6) — 2 визы ---
            new Visa(6, "KGZ", VisaType.Business, VisaStatus.Active, "KG-2024-015", new DateTime(2024, 1, 20), new DateTime(2024, 2, 1), new DateTime(2024, 12, 1)),
            new Visa(6, "UZB", VisaType.Tourist, VisaStatus.Active, "UZ-2024-016", new DateTime(2024, 3, 10), new DateTime(2024, 4, 1), new DateTime(2024, 10, 1)),

            // --- Morozova Olga (RUS, id=7) — 3 визы ---
            new Visa(7, "THA", VisaType.Tourist, VisaStatus.Active, "TH-2024-017", new DateTime(2024, 1, 5), new DateTime(2024, 2, 1), new DateTime(2024, 5, 1)),
            new Visa(7, "VNM", VisaType.Tourist, VisaStatus.Active, "VN-2024-018", new DateTime(2024, 2, 15), new DateTime(2024, 3, 1), new DateTime(2024, 6, 1)),
            new Visa(7, "IDN", VisaType.Tourist, VisaStatus.Expired, "ID-2023-019", new DateTime(2023, 8, 1), new DateTime(2023, 9, 1), new DateTime(2023, 12, 1)),

            // --- Mueller Lukas (DEU, id=8) — 2 визы ---
            new Visa(8, "USA", VisaType.Business, VisaStatus.Active, "US-2024-020", new DateTime(2024, 2, 1), new DateTime(2024, 3, 1), new DateTime(2025, 3, 1)),
            new Visa(8, "CAN", VisaType.Business, VisaStatus.Active, "CA-2024-021", new DateTime(2024, 4, 15), new DateTime(2024, 5, 1), new DateTime(2025, 5, 1)),

            // --- Dubois Camille (FRA, id=9) — 2 визы ---
            new Visa(9, "GBR", VisaType.Student, VisaStatus.Active, "GB-2024-022", new DateTime(2024, 1, 10), new DateTime(2024, 9, 1), new DateTime(2025, 6, 30)),
            new Visa(9, "IRL", VisaType.Tourist, VisaStatus.Active, "IE-2024-023", new DateTime(2024, 5, 20), new DateTime(2024, 6, 1), new DateTime(2024, 9, 1)),

            // --- Volkov Artem (RUS, id=10) — 3 визы ---
            new Visa(10, "SRB", VisaType.Tourist, VisaStatus.Active, "RS-2024-024", new DateTime(2024, 3, 1), new DateTime(2024, 4, 1), new DateTime(2024, 8, 1)),
            new Visa(10, "MNE", VisaType.Tourist, VisaStatus.Active, "ME-2024-025", new DateTime(2024, 5, 1), new DateTime(2024, 6, 1), new DateTime(2024, 9, 1)),
            new Visa(10, "BIH", VisaType.Tourist, VisaStatus.Cancelled, "BA-2024-026", new DateTime(2024, 2, 1), new DateTime(2024, 3, 1), new DateTime(2024, 7, 1)),

            // --- Lebedeva Maria (RUS, id=11) — 2 визы ---
            new Visa(11, "FIN", VisaType.Family, VisaStatus.Active, "FI-2024-027", new DateTime(2024, 1, 15), new DateTime(2024, 2, 1), new DateTime(2024, 12, 1)),
            new Visa(11, "SWE", VisaType.Family, VisaStatus.Active, "SE-2024-028", new DateTime(2024, 4, 1), new DateTime(2024, 5, 1), new DateTime(2024, 11, 1)),

            // --- Smith John (USA, дипломатический, id=12) — 3 визы ---
            new Visa(12, "RUS", VisaType.Diplomatic, VisaStatus.Active, "RU-2024-029", new DateTime(2024, 1, 1), new DateTime(2024, 2, 1), new DateTime(2025, 2, 1)),
            new Visa(12, "CHN", VisaType.Diplomatic, VisaStatus.Active, "CN-2024-030", new DateTime(2024, 3, 1), new DateTime(2024, 4, 1), new DateTime(2025, 4, 1)),
            new Visa(12, "JPN", VisaType.Diplomatic, VisaStatus.Active, "JP-2024-031", new DateTime(2024, 5, 1), new DateTime(2024, 6, 1), new DateTime(2025, 6, 1)),

            // --- Taylor Emily (GBR, id=13) — 2 визы ---
            new Visa(13, "AUS", VisaType.Work, VisaStatus.Active, "AU-2024-032", new DateTime(2024, 2, 1), new DateTime(2024, 3, 1), new DateTime(2026, 3, 1)),
            new Visa(13, "NZL", VisaType.Tourist, VisaStatus.Active, "NZ-2024-033", new DateTime(2024, 6, 1), new DateTime(2024, 7, 1), new DateTime(2024, 10, 1)),

            // --- Kozlov Nikita (RUS, id=14) — 2 визы ---
            new Visa(14, "ARE", VisaType.Work, VisaStatus.Active, "AE-2024-034", new DateTime(2024, 1, 10), new DateTime(2024, 2, 1), new DateTime(2025, 2, 1)),
            new Visa(14, "SAU", VisaType.Business, VisaStatus.Active, "SA-2024-035", new DateTime(2024, 3, 20), new DateTime(2024, 4, 1), new DateTime(2024, 10, 1)),

            // --- Novikova Daria (RUS, id=15) — 3 визы ---
            new Visa(15, "NOR", VisaType.Student, VisaStatus.Active, "NO-2024-036", new DateTime(2024, 1, 5), new DateTime(2024, 8, 1), new DateTime(2025, 6, 30)),
            new Visa(15, "DNK", VisaType.Student, VisaStatus.Active, "DK-2024-037", new DateTime(2024, 2, 1), new DateTime(2024, 8, 1), new DateTime(2025, 6, 30)),
            new Visa(15, "NLD", VisaType.Tourist, VisaStatus.Expired, "NL-2023-038", new DateTime(2023, 4, 1), new DateTime(2023, 5, 1), new DateTime(2023, 8, 1)),

            // --- Petrosyan Tigran (ARM, служебный, id=16) — 2 визы ---
            new Visa(16, "RUS", VisaType.Business, VisaStatus.Active, "RU-2024-039", new DateTime(2024, 2, 1), new DateTime(2024, 3, 1), new DateTime(2025, 3, 1)),
            new Visa(16, "GEO", VisaType.Business, VisaStatus.Active, "GE-2024-040", new DateTime(2024, 4, 1), new DateTime(2024, 5, 1), new DateTime(2024, 11, 1)),

            // --- Rossi Giulia (ITA, id=17) — 2 визы ---
            new Visa(17, "CHE", VisaType.Work, VisaStatus.Active, "CH-2024-041", new DateTime(2024, 1, 20), new DateTime(2024, 2, 1), new DateTime(2026, 2, 1)),
            new Visa(17, "AUT", VisaType.Tourist, VisaStatus.Active, "AT-2024-042", new DateTime(2024, 5, 1), new DateTime(2024, 6, 1), new DateTime(2024, 9, 1)),

            // --- Egorov Pavel (RUS, id=18) — 3 визы ---
            new Visa(18, "MEX", VisaType.Tourist, VisaStatus.Active, "MX-2024-043", new DateTime(2024, 2, 1), new DateTime(2024, 3, 1), new DateTime(2024, 6, 1)),
            new Visa(18, "CUB", VisaType.Tourist, VisaStatus.Active, "CU-2024-044", new DateTime(2024, 3, 15), new DateTime(2024, 4, 1), new DateTime(2024, 7, 1)),
            new Visa(18, "ARG", VisaType.Tourist, VisaStatus.Cancelled, "AR-2024-045", new DateTime(2024, 1, 10), new DateTime(2024, 2, 1), new DateTime(2024, 5, 1)),

            // --- Zaitseva Victoria (RUS, id=19) — 2 визы ---
            new Visa(19, "KOR", VisaType.Student, VisaStatus.Active, "KR-2024-046", new DateTime(2024, 1, 1), new DateTime(2024, 3, 1), new DateTime(2025, 3, 1)),
            new Visa(19, "JPN", VisaType.Student, VisaStatus.Active, "JP-2024-047", new DateTime(2024, 4, 1), new DateTime(2024, 9, 1), new DateTime(2025, 9, 1))
        };

        foreach (var item in testVisas)
        {
            _logic.CreateVisa(item);
        }
    }
}