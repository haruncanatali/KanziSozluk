using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace KanziSozluk.Application.Roles.Commands.Update
{
    public class UpdateRoleCommand : IRequest<BaseResponseModel<Unit>>
    {
        public long Id { get; set; }
        public string NewName { get; set; }

        public class Handler : IRequestHandler<UpdateRoleCommand, BaseResponseModel<Unit>>
        {
            private readonly RoleManager<Role> _roleManager;

            public Handler(RoleManager<Role> roleManager)
            {
                _roleManager = roleManager;
            }

            public async Task<BaseResponseModel<Unit>> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
            {
                Role? role = await _roleManager.FindByIdAsync(request.Id.ToString());

                if (role == null)
                {
                    throw new NotFoundException("Güncellemek istediğiniz rol bulunamadı.");
                }

                var existingRole = await _roleManager.FindByNameAsync(request.NewName);
                if (existingRole != null && existingRole.Id != role.Id)
                {
                    throw new BadRequestException("Bu rol adı zaten sistemde mevcut.");
                }

                role.Name = request.NewName;
                var result = await _roleManager.UpdateAsync(role);

                if (!result.Succeeded)
                {
                    throw new BadRequestException($"Rol güncellenirken hata oluştu: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }

                return BaseResponseModel<Unit>.Success(Unit.Value, "Rol başarıyla güncellendi.");
            }
        }
    }
}