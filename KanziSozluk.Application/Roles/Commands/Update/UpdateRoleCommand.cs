using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace KanziSozluk.Application.Roles.Commands.Update
{
    public class UpdateRoleCommand : IRequest<BaseResponseModel<long>>
    {
        public long Id { get; set; }
        public string Name { get; set; }

        public class Handler : IRequestHandler<UpdateRoleCommand, BaseResponseModel<long>>
        {
            private readonly RoleManager<Role> _roleManager;

            public Handler(RoleManager<Role> roleManager)
            {
                _roleManager = roleManager;
            }

            public async Task<BaseResponseModel<long>> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
            {
                Role? role = await _roleManager.FindByIdAsync(request.Id.ToString());

                if (role == null)
                {
                    throw new NotFoundException("Güncellemek istediğiniz rol bulunamadı.");
                }

                var existingRole = await _roleManager.FindByNameAsync(request.Name);
                if (existingRole != null && existingRole.Id != role.Id)
                {
                    throw new BadRequestException("Bu rol adı zaten sistemde mevcut.");
                }

                role.Name = request.Name;
                var result = await _roleManager.UpdateAsync(role);

                if (!result.Succeeded)
                {
                    throw new BadRequestException($"Rol güncellenirken hata oluştu: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }

                return BaseResponseModel<long>.Success(role.Id, "Rol başarıyla güncellendi.");
            }
        }
    }
}