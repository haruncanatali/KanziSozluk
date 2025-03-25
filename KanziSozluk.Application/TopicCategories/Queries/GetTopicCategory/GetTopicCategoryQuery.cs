using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.TopicCategories.Queries.GetTopicCategory
{
    public class GetTopicCategoryQuery : IRequest<BaseResponseModel<GetTopicCategoryVm>>
    {
        public long Id { get; set; }
    }
}
