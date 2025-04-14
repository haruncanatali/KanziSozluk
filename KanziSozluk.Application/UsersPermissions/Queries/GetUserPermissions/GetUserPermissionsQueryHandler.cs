using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Enums;
using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.CommonValues;
using KanziSozluk.Application.UsersPermissions.Queries.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.UsersPermissions.Queries.GetUserPermissions
{
    public class GetUserPermissionsQueryHandler : IRequestHandler<GetUserPermissionsQuery, BaseResponseModel<GetUserPermissionsVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public GetUserPermissionsQueryHandler(IApplicationContext context, IMapper mapper, IMediator mediator)
        {
            _context = context;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<BaseResponseModel<GetUserPermissionsVm>> Handle(GetUserPermissionsQuery request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCommonValuesQuery
            {
                CommonValuesType = DomainEnums.UserPermissions
            });

            if (result.Succeeded.PNot() || result.Data?.Count == 0)
                throw new BadRequestException("Sistemde geçerli yetki bilgileri bulunamadı.");

            var commonKeys = result.Data!.CommonValues.Select(x => x.Key).ToList();

            var userPermissions = await _context
                .UsersPermissions
                .Where(c => c.UserId == request.UserId && commonKeys.Contains(c.Permission))
                .ProjectTo<UserPermissionDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);


            return BaseResponseModel<GetUserPermissionsVm>
                .Success(new GetUserPermissionsVm{UserPermissions = userPermissions, Count = userPermissions.Count}, "Kullanıcı izinleri başarıyla getirildi.");
        }
    }
}
