namespace GPRSAdminPanel.Models;

public class TransferRecordViewModel
{
    public int Id { get; set; }
    public string? Msisdn { get; set; }
    public string? Amount { get; set; }
    public string? TraficName { get; set; }
    public string? By { get; set; }
    public string? Comment { get; set; }
    public string? RetCode { get; set; }
    public string? Status { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? TransferMsisdn { get; set; }
}
