using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.UsersPermissions.Commands.UpdateUserPermissionSp
{
    public class UpdateUserPermissionSpCommand : IRequest<BaseResponseModel<long>>
    {
        public long UserId { get; set; }
        public List<long> Permissions { get; set; }

        public class Handler : IRequestHandler<UpdateUserPermissionSpCommand, BaseResponseModel<long>>
        {
            private readonly IApplicationContext _context;
            private readonly UserManager<User> _userManager;

            public Handler(IApplicationContext context, UserManager<User> userManager)
            {
                _context = context;
                _userManager = userManager;
            }

            public async Task<BaseResponseModel<long>> Handle(UpdateUserPermissionSpCommand request, CancellationToken cancellationToken)
            {
                await using var transaction =
                    await ((DbContext)_context).Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    User? user = await _userManager.FindByIdAsync(request.UserId.ToString());

                    if (user == null)
                        throw new BadRequestException("Yetki eklenecek kullanıcı bulunamadı.");

                    var constPermissions = Enum.GetValues(typeof(UserPermission))
                        .Cast<UserPermission>()
                        .Select(x => (long)x)
                        .ToList();

                    if (request.Permissions.Any(x => !constPermissions.Contains(x)))
                        throw new BadRequestException("Yetki bilgileri hatalı.");

                    await _context.UsersPermissions
                        .Where(x => x.UserId == request.UserId)
                        .ExecuteDeleteAsync(cancellationToken);

                    await _context.SaveChangesAsync(cancellationToken);

                    await _context.UsersPermissions
                        .AddRangeAsync(request.Permissions.Select(x => new UsersPermission
                        {
                            UserId = request.UserId,
                            Permission = x
                        }), cancellationToken);

                    await _context.SaveChangesAsync(cancellationToken);

                    await transaction.CommitAsync(cancellationToken);

                    return BaseResponseModel<long>.Success(user.Id, "Kullanıcı yetkileri başarıyla güncellendi.");
                }
                catch (Exception e)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw new BadRequestException("Kullanıcı yetkileri düzenlenirken hata meydana geldi. Hata => "+ e.Message);
                }
            }
        }
    }
}
