using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Topics.Queries.Dtos;

namespace KanziSozluk.Application.Topics.Queries.GetTopics
{
    public class GetTopicsVm : PaginatedData
    {
        public List<TopicDto> Topics { get; set; }
    }
}
