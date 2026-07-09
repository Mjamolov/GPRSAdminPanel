using ClosedXML.Excel;
using GPRSAdminPanel.Models;

namespace GPRSAdminPanel.Services;

public class ExcelExportService
{
    public byte[] ExportTransfers(List<TransferRecordViewModel> records, TransferSource source)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add(TransferQueryService.GetSourceDisplayName(source));

        var headers = new List<string>
        {
            "ID", "MSISDN", "Amount", "TraficName"
        };

        if (source == TransferSource.TransferRequests3)
            headers.Add("By");

        headers.AddRange(new[] { "Comment", "retCode", "Status", "CreatedDate", "TransferMsisdn" });

        for (var i = 0; i < headers.Count; i++)
            worksheet.Cell(1, i + 1).Value = headers[i];

        var headerRow = worksheet.Row(1);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

        for (var row = 0; row < records.Count; row++)
        {
            var r = records[row];
            var col = 1;
            worksheet.Cell(row + 2, col++).Value = r.Id;
            worksheet.Cell(row + 2, col++).Value = r.Msisdn ?? "";
            worksheet.Cell(row + 2, col++).Value = r.Amount ?? "";
            worksheet.Cell(row + 2, col++).Value = r.TraficName ?? "";

            if (source == TransferSource.TransferRequests3)
                worksheet.Cell(row + 2, col++).Value = r.By ?? "";

            worksheet.Cell(row + 2, col++).Value = r.Comment ?? "";
            worksheet.Cell(row + 2, col++).Value = r.RetCode ?? "";
            worksheet.Cell(row + 2, col++).Value = r.Status ?? "";
            worksheet.Cell(row + 2, col++).Value = r.CreatedDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
            worksheet.Cell(row + 2, col).Value = r.TransferMsisdn ?? "";
        }

        worksheet.Columns().AdjustToContents();
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public byte[] ExportMegaBytePackages(List<MegaBytePackage> packages)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("MegaBytePackages");

        worksheet.Cell(1, 1).Value = "ID";
        worksheet.Cell(1, 2).Value = "MegaBytes";
        worksheet.Cell(1, 3).Value = "AddedDate";
        worksheet.Row(1).Style.Font.Bold = true;
        worksheet.Row(1).Style.Fill.BackgroundColor = XLColor.LightGray;

        for (var i = 0; i < packages.Count; i++)
        {
            worksheet.Cell(i + 2, 1).Value = packages[i].Id;
            worksheet.Cell(i + 2, 2).Value = packages[i].MegaBytes;
            worksheet.Cell(i + 2, 3).Value = packages[i].AddedDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
        }

        worksheet.Columns().AdjustToContents();
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
