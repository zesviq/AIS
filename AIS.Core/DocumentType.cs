namespace AIS.Core;

public class DocumentTypes
{
    /// <summary>
    /// Перечисление типов документов, которые могут быть выданы в системе управления паспортами.
    /// </summary>
    public enum DocumentType
    {
        NationalPassport,
        EmergencyPassport,
        DiplomaticPassport,
        OfficialPassport,
        RefugeePassport,
        AlienPassport,
        StatelessPersonPassport,
        UNTravelDocument,
        MilitaryPassport
    }


    /// <summary>
    /// Класс, предоставляющий описание типов документов, используемых в MRZ (Machine Readable Zone).
    /// </summary>
    public static readonly Dictionary<DocumentType, string> DocumentTypesToText = new()
    {
        [DocumentType.NationalPassport] = "Национальный/общегражданский паспорт (Regular Passport)",
        [DocumentType.EmergencyPassport] = "Экстренно выданный паспорт (Emergency Passport)",
        [DocumentType.DiplomaticPassport] = "Дипломатический паспорт (Diplomatic Passport)",
        [DocumentType.OfficialPassport] = "Официальный/служебный паспорт (Official Passport)",
        [DocumentType.RefugeePassport] = "Паспорт беженца (Refugee Travel Document)",
        [DocumentType.AlienPassport] = "Паспорт иностранца/негражданина (Alien Passport)",
        [DocumentType.StatelessPersonPassport] = "Паспорт лица без гражданства (Stateless Person Passport)",
        [DocumentType.UNTravelDocument] = "Пропуск ООН  (UN Travel Document)",
        [DocumentType.MilitaryPassport] = "Паспорт военнослужащего (Military Passport)"
    };


    /// <summary>
    /// Совмещает коды документов, используемые в MRZ (Machine Readable Zone), с их описаниями в Enum.
    /// </summary>
    public static readonly Dictionary<string, DocumentType> DocumentTypesByCode = new()
    {
        ["P"] = DocumentType.NationalPassport,
        
        ["PP"] = DocumentType.NationalPassport,
        ["PE"] = DocumentType.EmergencyPassport,
        ["PD"] = DocumentType.DiplomaticPassport,
        ["PO"] = DocumentType.OfficialPassport,
        ["PR"] = DocumentType.RefugeePassport,
        ["PT"] = DocumentType.AlienPassport,
        ["PS"] = DocumentType.StatelessPersonPassport,
        ["PL"] = DocumentType.UNTravelDocument,
        ["PM"] = DocumentType.MilitaryPassport
    };
}