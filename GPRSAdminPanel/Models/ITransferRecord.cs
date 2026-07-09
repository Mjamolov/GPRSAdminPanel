namespace GPRSAdminPanel.Models;

public interface ITransferRecord
{
    int Id { get; }
    string Msisdn { get; }
    string Amount { get; }
    string TraficName { get; }
    string? Comment { get; }
    string? RetCode { get; }
    string? Status { get; }
    DateTime? CreatedDate { get; }
    string? TransferMsisdn { get; }
}
