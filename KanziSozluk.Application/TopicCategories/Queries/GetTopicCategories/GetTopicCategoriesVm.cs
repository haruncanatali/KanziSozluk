using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.TopicCategories.Queries.Dtos;

namespace KanziSozluk.Application.TopicCategories.Queries.GetTopicCategories
{
    public class GetTopicCategoriesVm : PaginatedData
    {
        public List<TopicCategoryDto> TopicCategories { get; set; }
    }
}
