using KanziSozluk.Application.Common.Enums;
using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.CommonValues
{
    public class GetCommonValuesQuery : IRequest<BaseResponseModel<GetCommonValuesVm>>
    {
        public DomainEnums CommonValuesType { get; set; }
    }
}
