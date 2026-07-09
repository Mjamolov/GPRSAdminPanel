using GPRSAdminPanel.Constants;
using GPRSAdminPanel.Models;
using GPRSAdminPanel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GPRSAdminPanel.Controllers;

[Authorize(Roles = $"{Roles.Admin},{Roles.Marketing}")]
public class TransfersController : Controller
{
    private readonly TransferQueryService _transferService;
    private readonly ExcelExportService _excelService;

    public TransfersController(TransferQueryService transferService, ExcelExportService excelService)
    {
        _transferService = transferService;
        _excelService = excelService;
    }

    public async Task<IActionResult> Index(TransferFilterViewModel filter)
    {
        filter.PageSize = TransferQueryService.NormalizePageSize(filter.PageSize);
        if (filter.Page < 1) filter.Page = 1;

        var (records, totalCount) = await _transferService.GetTransfersAsync(filter, paginate: true);
        filter.Records = records;
        filter.TotalCount = totalCount;

        return View(filter);
    }

    public async Task<IActionResult> Export(TransferFilterViewModel filter)
    {
        var (records, _) = await _transferService.GetTransfersAsync(filter, paginate: false);
        var bytes = _excelService.ExportTransfers(records, filter.Source);
        var fileName = $"transfers_{filter.Source}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }
}
