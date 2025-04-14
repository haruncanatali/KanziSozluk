using System.Globalization;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Statistics.Queries.Dtos;
using KanziSozluk.Domain.Enums;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Statistics.Queries.GetStatistics
{
    public class GetStatisticsQueryHandler : IRequestHandler<GetStatisticsQuery, BaseResponseModel<GetStatisticsVm>>
    {
        private readonly IApplicationContext _context;
        private readonly UserManager<User> _userManager;

        public GetStatisticsQueryHandler(IApplicationContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<BaseResponseModel<GetStatisticsVm>> Handle(GetStatisticsQuery request, CancellationToken cancellationToken)
        {
            StatisticDto retVal = new StatisticDto();

            retVal.UserCount = await _context.Users.CountAsync(cancellationToken);
            retVal.EntryCount = await _context.Entries.CountAsync(cancellationToken);
            retVal.TopicCount = await _context.Topics.CountAsync(cancellationToken);
            retVal.NumberOfVisitors = await _context.LoginRecords.CountAsync(cancellationToken);
            retVal.NumberOfComplaints = await _context.Complaints.CountAsync(cancellationToken);
            retVal.NumberOfComplaintsResolved = await _context.Complaints.CountAsync(c => c.ComplaintStatus == ComplaintStatus.Solved, cancellationToken);

            retVal.TopicEntryChartData = await _context.Topics
                .Where(c=>c.CreatedAt.Year == DateTime.Now.Year)
                .GroupBy(x => new { x.CreatedAt.Month, x.CreatedAt.Year })
                .Select(x => new TopicEntryChartSingleData
                {
                    NumberOfOpenedTopics = x.Count(),
                    NumberOfOpenedEntry = _context.Entries.Count(e => e.TopicId == x.Key.Month),
                    Month = new DateTime(x.Key.Year, x.Key.Month, 1).ToString("MMMM", new CultureInfo("tr-TR")),
                })
                .ToListAsync(cancellationToken);

            retVal.UserStatusEntryChartData = await _context.Users
                .Where(u => u.CreatedAt.Year == DateTime.Now.Year)
                .GroupBy(x => new { x.CreatedAt.Month, x.CreatedAt.Year })
                .Select(x => new UserStatusEntryChartSingleData
                {
                    NumberOfActiveUsers = x.Count(u => u.Status == UserStatus.Active),
                    NumberOfPassiveUsers = x.Count(u => u.Status == UserStatus.Passive),
                    EntryCount = _context.Entries.Count(e => e.CreatedAt.Month == x.Key.Month && e.CreatedAt.Year == x.Key.Year),
                    Month = new DateTime(x.Key.Year, x.Key.Month, 1).ToString("MMMM", new CultureInfo("tr-TR"))
                })
                .ToListAsync(cancellationToken);

            retVal.ComplaintMonthData = await _context.Complaints
                .Where(c => c.CreatedAt.Year == DateTime.Now.Year)
                .GroupBy(c => new { c.CreatedAt.Year, c.CreatedAt.Month })
                .Select(g => new ComplaintMonthSingleData
                {
                    ComplaintCount = g.Count(),
                    Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM", new CultureInfo("tr-TR"))
                })
                .ToListAsync(cancellationToken);

            return BaseResponseModel<GetStatisticsVm>.Success(
                new GetStatisticsVm { Statistic = retVal },
                "İstatistikler başarıyla getirildi."
            );

        }
    }
}
