using KanziSozluk.Application.Common.Enums;
using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.CommonValues;
using KanziSozluk.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.UsersPermissions.Commands.Update
{
    public class UpdateUserPermissionCommand : IRequest<BaseResponseModel<long>>
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long Permission { get; set; }

        public class Handler : IRequestHandler<UpdateUserPermissionCommand, BaseResponseModel<long>>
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

            public async Task<BaseResponseModel<long>> Handle(UpdateUserPermissionCommand request, CancellationToken cancellationToken)
            {
                var entity = await _context.UsersPermissions.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (entity == null)
                    throw new BadRequestException("Güncellenecek kullanıcı izni bulunamadı.");

                bool isAuthUser = await _context
                    .UsersPermissions
                    .AnyAsync(c => c.UserId == _currentUserService.UserId && c.Permission == (int)UserPermission.Admin, cancellationToken);

                if (isAuthUser.PNot())
                    throw new BadRequestException("Bu işlemi yapmaya yetkiniz yoktur.");

                var result = await _mediator.Send(new GetCommonValuesQuery
                {
                    CommonValuesType = DomainEnums.UserPermissions
                });

                if (result.Succeeded.PNot() || result.Data.CommonValues.Any(c => c.Key == request.Permission).PNot())
                    throw new BadRequestException("Geçersiz yetki bilgisi alındı.");

                entity.UserId = request.UserId;
                entity.Permission = request.Permission;

                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<long>.Success(entity.Id, "Kullanıcı izi başarıyla güncellendi.");
            }
        }
    }
}
