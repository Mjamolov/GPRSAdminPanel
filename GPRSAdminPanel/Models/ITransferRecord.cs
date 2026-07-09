namespace GPRSAdminPanel.Models;

public interface ITransferRecord
{
    int Id { get; }
    string? Msisdn { get; }
    decimal? Amount { get; }
    string? TraficName { get; }
    string? Comment { get; }
    int? RetCode { get; }
    string? Status { get; }
    DateTime? CreatedDate { get; }
    string? TransferMsisdn { get; }
}
