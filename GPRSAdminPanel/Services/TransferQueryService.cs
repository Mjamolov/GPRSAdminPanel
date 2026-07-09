using GPRSAdminPanel.Data;
using GPRSAdminPanel.Models;
using Microsoft.EntityFrameworkCore;

namespace GPRSAdminPanel.Services;

public class TransferQueryService
{
    private readonly ApplicationDbContext _context;

    public TransferQueryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(List<TransferRecordViewModel> Records, int TotalCount)> GetTransfersAsync(
        TransferFilterViewModel filter, bool paginate = true)
    {
        return filter.Source switch
        {
            TransferSource.FixedTransferMB => await QueryFixedTransfer(filter, paginate),
            TransferSource.TransferRequests => await QueryTransferRequests(filter, paginate),
            TransferSource.TransferRequests2 => await QueryTransferRequests2(filter, paginate),
            TransferSource.TransferRequests3 => await QueryTransferRequests3(filter, paginate),
            _ => (new List<TransferRecordViewModel>(), 0)
        };
    }

    private async Task<(List<TransferRecordViewModel>, int)> QueryFixedTransfer(
        TransferFilterViewModel filter, bool paginate)
    {
        var query = _context.FixedTransferMB.AsQueryable();
        query = ApplyCommonFilters(query, filter);

        var totalCount = await query.CountAsync();
        query = query.OrderByDescending(e => e.CreatedDate);

        if (paginate)
            query = ApplyPagination(query, filter);

        var records = await query.Select(e => new TransferRecordViewModel
        {
            Id = e.Id,
            Msisdn = e.Msisdn,
            Amount = e.Amount,
            TraficName = e.TraficName,
            Comment = e.Comment,
            RetCode = e.RetCode,
            Status = e.Status,
            CreatedDate = e.CreatedDate,
            TransferMsisdn = e.TransferMsisdn
        }).ToListAsync();
        return (records, totalCount);
    }

    private async Task<(List<TransferRecordViewModel>, int)> QueryTransferRequests(
        TransferFilterViewModel filter, bool paginate)
    {
        var query = _context.TransferRequests.AsQueryable();
        query = ApplyCommonFilters(query, filter);

        var totalCount = await query.CountAsync();
        query = query.OrderByDescending(e => e.CreatedDate);

        if (paginate)
            query = ApplyPagination(query, filter);

        var records = await query.Select(e => new TransferRecordViewModel
        {
            Id = e.Id,
            Msisdn = e.Msisdn,
            Amount = e.Amount,
            TraficName = e.TraficName,
            Comment = e.Comment,
            RetCode = e.RetCode,
            Status = e.Status,
            CreatedDate = e.CreatedDate,
            TransferMsisdn = e.TransferMsisdn
        }).ToListAsync();
        return (records, totalCount);
    }

    private async Task<(List<TransferRecordViewModel>, int)> QueryTransferRequests2(
        TransferFilterViewModel filter, bool paginate)
    {
        var query = _context.TransferRequests2.AsQueryable();
        query = ApplyCommonFilters(query, filter);

        var totalCount = await query.CountAsync();
        query = query.OrderByDescending(e => e.CreatedDate);

        if (paginate)
            query = ApplyPagination(query, filter);

        var records = await query.Select(e => new TransferRecordViewModel
        {
            Id = e.Id,
            Msisdn = e.Msisdn,
            Amount = e.Amount,
            TraficName = e.TraficName,
            Comment = e.Comment,
            RetCode = e.RetCode,
            Status = e.Status,
            CreatedDate = e.CreatedDate,
            TransferMsisdn = e.TransferMsisdn
        }).ToListAsync();
        return (records, totalCount);
    }

    private async Task<(List<TransferRecordViewModel>, int)> QueryTransferRequests3(
        TransferFilterViewModel filter, bool paginate)
    {
        var query = _context.TransferRequests3.AsQueryable();
        query = ApplyCommonFilters(query, filter);

        var totalCount = await query.CountAsync();
        query = query.OrderByDescending(e => e.CreatedDate);

        if (paginate)
            query = ApplyPagination(query, filter);

        var records = await query.Select(e => new TransferRecordViewModel
        {
            Id = e.Id,
            Msisdn = e.Msisdn,
            Amount = e.Amount,
            TraficName = e.TraficName,
            By = e.By,
            Comment = e.Comment,
            RetCode = e.RetCode,
            Status = e.Status,
            CreatedDate = e.CreatedDate,
            TransferMsisdn = e.TransferMsisdn
        }).ToListAsync();

        return (records, totalCount);
    }

    private static IQueryable<T> ApplyCommonFilters<T>(IQueryable<T> query, TransferFilterViewModel filter)
        where T : class, ITransferRecord
    {
        if (filter.DateFrom.HasValue)
        {
            var from = filter.DateFrom.Value.Date;
            query = query.Where(e => e.CreatedDate >= from);
        }

        if (filter.DateTo.HasValue)
        {
            var to = filter.DateTo.Value.Date.AddDays(1);
            query = query.Where(e => e.CreatedDate < to);
        }

        if (!string.IsNullOrWhiteSpace(filter.Msisdn))
        {
            var msisdn = filter.Msisdn.Trim();
            query = query.Where(e => e.Msisdn != null && e.Msisdn.Contains(msisdn));
        }

        if (filter.SuccessfulOnly)
            query = query.Where(e => e.RetCode == "0");

        return query;
    }

    private static IQueryable<T> ApplyPagination<T>(IQueryable<T> query, TransferFilterViewModel filter)
    {
        var pageSize = NormalizePageSize(filter.PageSize);
        var page = Math.Max(1, filter.Page);
        return query.Skip((page - 1) * pageSize).Take(pageSize);
    }

    public static int NormalizePageSize(int pageSize) =>
        TransferFilterViewModel.PageSizeOptions.Contains(pageSize) ? pageSize : 30;

    public static string GetSourceDisplayName(TransferSource source) => source switch
    {
        TransferSource.FixedTransferMB => "FixedTransferMB",
        TransferSource.TransferRequests => "Transfer_requests",
        TransferSource.TransferRequests2 => "Transfer_requests2",
        TransferSource.TransferRequests3 => "Transfer_requests3",
        _ => source.ToString()
    };
}
