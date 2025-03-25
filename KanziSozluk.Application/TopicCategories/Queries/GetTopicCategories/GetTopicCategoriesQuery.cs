using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using MediatR;

namespace KanziSozluk.Application.TopicCategories.Queries.GetTopicCategories
{
    public class GetTopicCategoriesQuery : IRequest<BaseResponseModel<GetTopicCategoriesVm>>
    {
        public string? Name { get; set; }
        public TopicCategoryStatus? Status { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
