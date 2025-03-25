using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace KanziSozluk.Application.Roles.Commands.Delete
{
    public class DeleteRoleCommand : IRequest<BaseResponseModel<Unit>>
    {
        public long Id { get; set; }

        public class Handler : IRequestHandler<DeleteRoleCommand, BaseResponseModel<Unit>>
        {
            private readonly RoleManager<Role> _roleManager;
            private readonly UserManager<User> _userManager;

            public Handler(RoleManager<Role> roleManager, UserManager<User> userManager)
            {
                _roleManager = roleManager;
                _userManager = userManager;
            }

            public async Task<BaseResponseModel<Unit>> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
            {
                Role? role = await _roleManager.FindByIdAsync(request.Id.ToString());

                if (role == null)
                {
                    throw new NotFoundException("Silmek istediğiniz rol bulunamadı.");
                }

                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);
                if (usersInRole.Any())
                {
                    throw new BadRequestException("Bu rolü kullanan kullanıcılar var. Önce bu kullanıcıları başka bir role taşımalısınız.");
                }

                var result = await _roleManager.DeleteAsync(role);
                if (!result.Succeeded)
                {
                    throw new BadRequestException($"Rol silinirken bir hata oluştu: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }

                return BaseResponseModel<Unit>.Success(Unit.Value, "Rol başarıyla silindi.");
            }
        }
    }
}
