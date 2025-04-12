using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace KanziSozluk.Application.Roles.Commands.Create
{
    public class CreateRoleCommand : IRequest<BaseResponseModel<long>>
    {
        public string Name { get; set; }

        public class Handler : IRequestHandler<CreateRoleCommand, BaseResponseModel<long>>
        {
            private readonly RoleManager<Role> _roleManager;

            public Handler(RoleManager<Role> roleManager)
            {
                _roleManager = roleManager;
            }

            public async Task<BaseResponseModel<long>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
            {
                Role? role = await _roleManager.FindByNameAsync(request.Name);

                if (role != null)
                {
                    throw new BadRequestException("Rol zaten sistemde eklidir.");
                }

                Role newRole = new Role
                {
                    Name = request.Name
                };

                await _roleManager.CreateAsync(newRole);

                return BaseResponseModel<long>.Success(newRole.Id, "Rol başarıyla eklendi.");
            }
        }
    }
}
