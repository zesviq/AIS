namespace AIS.Core;

public class TestData
{
    public static void LoadPassports(Logic _logic)
    {
        List<Passport> testPassports = new List<Passport>
        {
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "RUS",
                "Ivanov",
                "Alexey",
                "4501123456",
                "RUS",
                "M",
                new DateTime(1990, 5, 14),
                new DateTime(2035, 5, 14),
                "123-456-789 01",
                "Москва, Россия"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "RUS",
                "Smirnova",
                "Elena",
                "4502987654",
                "RUS",
                "F",
                new DateTime(1988, 11, 2),
                new DateTime(2033, 11, 2),
                "987-654-321 02",
                "Санкт-Петербург, Россия"
            ),
            new Passport(
                DocumentTypes.DocumentType.DiplomaticPassport,
                "RUS",
                "Sokolov",
                "Dmitry",
                "1000456789",
                "RUS",
                "M",
                new DateTime(1975, 3, 21),
                new DateTime(2028, 3, 21),
                "456-123-789 03",
                "Екатеринбург, Россия"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "RUS",
                "Kuznetsova",
                "Anna",
                "4015654321",
                "RUS",
                "F",
                new DateTime(1995, 7, 19),
                new DateTime(2040, 7, 19),
                "321-654-987 04",
                "Новосибирск, Россия"
            ),
            new Passport(
                DocumentTypes.DocumentType.StatelessPersonPassport,
                "RUS",
                "Popov",
                "Sergey",
                "2000112233",
                "RUS",
                "M",
                new DateTime(1982, 9, 30),
                new DateTime(2029, 9, 30),
                "111-222-333 05",
                "Казань, Россия"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "BLR",
                "Kovalenko",
                "Maxim",
                "MP3456789",
                "BLR",
                "M",
                new DateTime(1992, 1, 12),
                new DateTime(2032, 1, 12),
                "3120192A001PB5",
                "Минск, Беларусь"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "KAZ",
                "Nurlanov",
                "Arman",
                "N09876543",
                "KAZ",
                "M",
                new DateTime(1989, 4, 25),
                new DateTime(2034, 4, 25),
                "890425300123",
                "Алматы, Казахстан"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "RUS",
                "Morozova",
                "Olga",
                "4618778899",
                "RUS",
                "F",
                new DateTime(1999, 12, 5),
                new DateTime(2044, 12, 5),
                "777-888-999 08",
                "Краснодар, Россия"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "DEU",
                "Mueller",
                "Lukas",
                "C01X00T47",
                "DEU",
                "M",
                new DateTime(1985, 6, 17),
                new DateTime(2031, 6, 17),
                "850617M4421",
                "Берлин, Германия"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "FRA",
                "Dubois",
                "Camille",
                "19AV45612",
                "FRA",
                "F",
                new DateTime(1993, 8, 23),
                new DateTime(2033, 8, 23),
                "930875114209",
                "Париж, Франция"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "RUS",
                "Volkov",
                "Artem",
                "4519334455",
                "RUS",
                "M",
                new DateTime(2001, 2, 14),
                new DateTime(2046, 2, 14),
                "333-444-555 11",
                "Самара, Россия"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "RUS",
                "Lebedeva",
                "Maria",
                "4514223344",
                "RUS",
                "F",
                new DateTime(1991, 10, 9),
                new DateTime(2036, 10, 9),
                "222-333-444 12",
                "Нижний Новгород, Россия"
            ),
            new Passport(
                DocumentTypes.DocumentType.DiplomaticPassport,
                "USA",
                "Smith",
                "John",
                "910234567",
                "USA",
                "M",
                new DateTime(1978, 11, 29),
                new DateTime(2028, 11, 29),
                "555-01-9988",
                "Нью-Йорк, США"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "GBR",
                "Taylor",
                "Emily",
                "531987654",
                "GBR",
                "F",
                new DateTime(1994, 3, 3),
                new DateTime(2034, 3, 3),
                "QQ 12 34 56 C",
                "Лондон, Великобритания"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "RUS",
                "Kozlov",
                "Nikita",
                "4520556677",
                "RUS",
                "M",
                new DateTime(1997, 5, 28),
                new DateTime(2042, 5, 28),
                "555-666-777 15",
                "Ростов-на-Дону, Россия"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "RUS",
                "Novikova",
                "Daria",
                "4517889900",
                "RUS",
                "F",
                new DateTime(1996, 9, 11),
                new DateTime(2041, 9, 11),
                "888-999-000 16",
                "Уфа, Россия"
            ),
            new Passport(
                DocumentTypes.DocumentType.OfficialPassport,
                "ARM",
                "Petrosyan",
                "Tigran",
                "AS0123456",
                "ARM",
                "M",
                new DateTime(1984, 7, 7),
                new DateTime(2029, 7, 7),
                "0707840123",
                "Ереван, Армения"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "ITA",
                "Rossi",
                "Giulia",
                "YA9876543",
                "ITA",
                "F",
                new DateTime(1990, 4, 18),
                new DateTime(2030, 4, 18),
                "RSSGLI90D58H501Z",
                "Рим, Италия"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "RUS",
                "Egorov",
                "Pavel",
                "4511667788",
                "RUS",
                "M",
                new DateTime(1987, 12, 31),
                new DateTime(2032, 12, 31),
                "666-777-888 19",
                "Воронеж, Россия"
            ),
            new Passport(
                DocumentTypes.DocumentType.NationalPassport,
                "RUS",
                "Zaitseva",
                "Victoria",
                "4521990011",
                "RUS",
                "F",
                new DateTime(2003, 8, 15),
                new DateTime(2048, 8, 15),
                "999-000-111 20",
                "Сочи, Россия"
            )
        };

        foreach (var item in testPassports)
        {
            _logic.CreatePassport(item);
        }

    }
}