using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Roles.Queries.GetRolesKeyValue
{
    public class GetRolesKeyValueQueryHandler : IRequestHandler<GetRolesKeyValueQuery, BaseResponseModel<GetRolesKeyValueVm>>
    {
        private readonly RoleManager<Role> _roleManager;

        public GetRolesKeyValueQueryHandler(RoleManager<Role> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<BaseResponseModel<GetRolesKeyValueVm>> Handle(GetRolesKeyValueQuery request, CancellationToken cancellationToken)
        {
            List<KeyValueModel> roles = await _roleManager.Roles
                .Select(role => new KeyValueModel
                {
                    Key = role.Id,
                    Value = role.Name.SafeTrim()
                })
                .ToListAsync(cancellationToken);

            return BaseResponseModel<GetRolesKeyValueVm>.Success(new GetRolesKeyValueVm
            {
                Roles = roles
            }, "Rol kvp modeli başarıyla getirildi.");
        }
    }
}
