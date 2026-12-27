namespace AIS.Core.DTO;

public sealed class PassportDto
{
    public int? Id { get; set; }
    public DocumentTypes.DocumentType Type { get; set; }
    public string? IssuingAuthority { get; set; }
    public string Surname { get; set; } = "";
    public string GivenNames { get; set; } = "";
    public string PassportNumber { get; set; } = "";
    public string Nationality { get; set; } = "";
    public string? Sex { get; set; }
    public string? PlaceOfBirth { get; set; }
    public string? PersonalNumber { get; set; }
    public DateTime DateOfIssue { get; set; }
    public DateTime ExpiryDate { get; set; }
    public DateTime DateOfBirth { get; set; }
}
