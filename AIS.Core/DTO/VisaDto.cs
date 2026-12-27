namespace AIS.Core.DTO;

public sealed class VisaDto
{
    public int? Id { get; set; }
    public int PassportId { get; set; }
    public string Country { get; set; } = "";
    public VisaType? Type { get; set; }
    public string Number { get; set; } = "";
    public DateTime? IssueDate { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public VisaStatus Status { get; set; }
}
