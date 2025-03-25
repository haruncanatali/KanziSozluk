using KanziSozluk.Application.Common.Enums;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using MediatR;

namespace KanziSozluk.Application.CommonValues
{
    public class GetCommonValuesQueryHandler : IRequestHandler<GetCommonValuesQuery, BaseResponseModel<GetCommonValuesVm>>
    {
        public async Task<BaseResponseModel<GetCommonValuesVm>> Handle(GetCommonValuesQuery request, CancellationToken cancellationToken)
        {
            List<KeyValueModel> model = new List<KeyValueModel>();

            switch (request.CommonValuesType)
            {
                case DomainEnums.FileRoot:
                    model = Enum.GetValues(typeof(FileRoot)).Cast<FileRoot>().Select(x => new KeyValueModel { Key = (int)x, Value = x.GetDescription() }).ToList();
                    break;
                case DomainEnums.EntryStatus:
                    model = Enum.GetValues(typeof(EntryStatus)).Cast<EntryStatus>().Select(x => new KeyValueModel { Key = (int)x, Value = x.GetDescription() }).ToList();
                    break;
                case DomainEnums.Gender:
                    model = Enum.GetValues(typeof(Gender)).Cast<EntryStatus>().Select(x => new KeyValueModel { Key = (int)x, Value = x.GetDescription() }).ToList();
                    break;
                case DomainEnums.TopicCategoryStatus:
                    model = Enum.GetValues(typeof(TopicCategoryStatus)).Cast<TopicCategoryStatus>().Select(x => new KeyValueModel { Key = (int)x, Value = x.GetDescription() }).ToList();
                    break;
                case DomainEnums.TopicStatus:
                    model = Enum.GetValues(typeof(TopicStatus)).Cast<TopicStatus>().Select(x => new KeyValueModel { Key = (int)x, Value = x.GetDescription() }).ToList();
                    break;
                case DomainEnums.UserPermissions:
                    model = Enum.GetValues(typeof(UserPermission)).Cast<UserPermission>().Select(x => new KeyValueModel { Key = (int)x, Value = x.GetDescription() }).ToList();
                    break;
            }

            return BaseResponseModel<GetCommonValuesVm>.Success(new GetCommonValuesVm{CommonValues = model, Count = model.Count}, "Yaygın değerler başarıyla getirildi.");
        }
    }
}
