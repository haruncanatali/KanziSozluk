using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.UsersPermissions.Commands.Delete
{
    public class DeleteUserPermissionCommand : IRequest<BaseResponseModel<Unit>>
    {
        public long Id { get; set; }

        public class Handler : IRequestHandler<DeleteUserPermissionCommand, BaseResponseModel<Unit>>
        {
            private readonly IApplicationContext _context;
            private readonly ICurrentUserService _currentUserService;

            public Handler(IApplicationContext context, ICurrentUserService currentUserService)
            {
                _context = context;
                _currentUserService = currentUserService;
            }

            public async Task<BaseResponseModel<Unit>> Handle(DeleteUserPermissionCommand request, CancellationToken cancellationToken)
            {
                var entity = await _context
                    .UsersPermissions
                    .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (entity == null)
                    throw new BadRequestException("Silinecek kullanıcı izni bulunamadı.");

                bool isAuthUser = await _context
                    .UsersPermissions
                    .AnyAsync(c => c.UserId == _currentUserService.UserId && c.Permission == (int)UserPermission.Admin, cancellationToken);

                if (isAuthUser.PNot())
                    throw new BadRequestException("Bu işlemi yapmaya yetkiniz yoktur.");

                _context.UsersPermissions.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<Unit>.Success(Unit.Value, "Kullanıcı izni başarıyla silindi.");
            }
        }
    }
}
