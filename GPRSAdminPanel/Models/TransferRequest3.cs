namespace GPRSAdminPanel.Models;

public class TransferRequest3 : ITransferRecord
{
    public int Id { get; set; }
    public string Msisdn { get; set; } = string.Empty;
    public string Amount { get; set; } = string.Empty;
    public string TraficName { get; set; } = string.Empty;
    public string? By { get; set; }
    public string? Comment { get; set; }
    public string? RetCode { get; set; }
    public string? Status { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? TransferMsisdn { get; set; }
}
