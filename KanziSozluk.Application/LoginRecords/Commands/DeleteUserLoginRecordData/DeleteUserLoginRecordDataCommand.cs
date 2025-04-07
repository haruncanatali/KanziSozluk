using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.LoginRecords.Commands.DeleteUserLoginRecordData
{
    public class DeleteUserLoginRecordDataCommand : IRequest<BaseResponseModel<Unit>>
    {
        public long UserId { get; set; }

        public class Handler : IRequestHandler<DeleteUserLoginRecordDataCommand, BaseResponseModel<Unit>>
        {
            private readonly IApplicationContext _context;
            private readonly UserManager<User> _userManager;

            public Handler(IApplicationContext context, UserManager<User> userManager)
            {
                _context = context;
                _userManager = userManager;
            }

            public async Task<BaseResponseModel<Unit>> Handle(DeleteUserLoginRecordDataCommand request, CancellationToken cancellationToken)
            {
                User? user = await _userManager.FindByIdAsync(request.UserId.ToString());

                if (user == null)
                    throw new BadRequestException("Giriş kayıtları silinecek kullanıcı bulunamadı.");

                List<LoginRecord> loginRecords = await _context
                    .LoginRecords
                    .Where(c => c.CreatedBy == user.Id)
                    .ToListAsync(cancellationToken);

                if (loginRecords?.Count > 0)
                {
                    _context.LoginRecords.RemoveRange(loginRecords);
                    await _context.SaveChangesAsync(cancellationToken);
                }

                return BaseResponseModel<Unit>.Success(Unit.Value, "Kullanıcının kayıtları başarıyla silindi.");
            }
        }
    }
}
