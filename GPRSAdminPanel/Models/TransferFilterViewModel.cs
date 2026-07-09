using System.ComponentModel.DataAnnotations;

namespace GPRSAdminPanel.Models;

public class TransferFilterViewModel
{
    [Display(Name = "Источник данных")]
    public TransferSource Source { get; set; } = TransferSource.FixedTransferMB;

    [Display(Name = "Дата с")]
    [DataType(DataType.Date)]
    public DateTime? DateFrom { get; set; }

    [Display(Name = "Дата по")]
    [DataType(DataType.Date)]
    public DateTime? DateTo { get; set; }

    [Display(Name = "MSISDN")]
    public string? Msisdn { get; set; }

    [Display(Name = "Только успешные (retCode = 0)")]
    public bool SuccessfulOnly { get; set; }

    public int Page { get; set; } = 1;

    [Display(Name = "Записей на странице")]
    public int PageSize { get; set; } = 30;

    public int TotalCount { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;

    public List<TransferRecordViewModel> Records { get; set; } = new();

    public static readonly int[] PageSizeOptions = { 30, 50, 100 };
}
