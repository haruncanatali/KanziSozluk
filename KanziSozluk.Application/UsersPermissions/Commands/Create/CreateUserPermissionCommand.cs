using KanziSozluk.Application.Common.Enums;
using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.CommonValues;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.UsersPermissions.Commands.Create
{
    public class CreateUserPermissionCommand : IRequest<BaseResponseModel<long>>
    {
        public long UserId { get; set; }
        public int Permission { get; set; }

        public class Handler : IRequestHandler<CreateUserPermissionCommand, BaseResponseModel<long>>
        {
            private readonly IApplicationContext _context;
            private readonly IMediator _mediator;
            private readonly ICurrentUserService _currentUserService;

            public Handler(IApplicationContext context, IMediator mediator, ICurrentUserService currentUserService)
            {
                _context = context;
                _mediator = mediator;
                _currentUserService = currentUserService;
            }

            public async Task<BaseResponseModel<long>> Handle(CreateUserPermissionCommand request, CancellationToken cancellationToken)
            {
                bool isUserExist = await _context
                    .UsersPermissions
                    .AnyAsync(c=>c.UserId == request.UserId && c.Permission == request.Permission, cancellationToken);

                if (isUserExist)
                    throw new BadRequestException("Bu yetki zaten kullanıcıda bulunmaktadır.");

                bool isAuthUser = await _context
                        .UsersPermissions
                        .AnyAsync(c => c.UserId == _currentUserService.UserId && c.Permission == (int)UserPermission.Admin, cancellationToken);

                if (isAuthUser.PNot())
                    throw new BadRequestException("Bu işlemi yapmaya yetkiniz yoktur.");

                var result = await _mediator.Send(new GetCommonValuesQuery
                {
                    CommonValuesType = DomainEnums.UserPermissions
                });

                if(result.Succeeded.PNot() || result.Data.CommonValues.Any(c=>c.Key == request.Permission).PNot())
                    throw new BadRequestException("Geçersiz yetki bilgisi alındı.");

                var entity = new UsersPermission
                {
                    UserId = request.UserId,
                    Permission = request.Permission
                };

                await _context.UsersPermissions.AddAsync(entity, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<long>.Success(entity.Id, "Kullanıcı yetkisi başarıyla oluşturuldu.");
            }
        }
    }
}
