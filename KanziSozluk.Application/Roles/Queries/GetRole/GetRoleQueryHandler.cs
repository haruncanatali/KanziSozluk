using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Roles.Queries.Dtos;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Roles.Queries.GetRole
{
    public class GetRoleQueryHandler : IRequestHandler<GetRoleQuery, BaseResponseModel<GetRoleVm>>
    {
        private readonly RoleManager<Role> _roleManager;
        private readonly IMapper _mapper;

        public GetRoleQueryHandler(RoleManager<Role> roleManager, IMapper mapper)
        {
            _roleManager = roleManager;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetRoleVm>> Handle(GetRoleQuery request, CancellationToken cancellationToken)
        {
            var role = await _roleManager
                .Roles
                .Where(c=>c.Id == request.Id)
                .ProjectTo<RoleDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);

            return BaseResponseModel<GetRoleVm>.Success(new GetRoleVm{Role = role}, "Rol başarıyla getirildi.");
        }
    }
}
