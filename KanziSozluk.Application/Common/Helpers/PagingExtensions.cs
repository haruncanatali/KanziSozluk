using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Common.Helpers
{
    public static class PagingExtensions
    {
        public async static Task<(List<T> Items, int TotalCount)> PagingListAsync<T>(
            this IQueryable<T> queryableEntities, int page, int pageSize, CancellationToken cancellationToken)
        {
            int totalCount = await queryableEntities.CountAsync(cancellationToken);

            if (page == 0 || pageSize == 0)
            {
                return (await queryableEntities.ToListAsync(cancellationToken), totalCount);
            }

            var items = await queryableEntities
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

    }
}
