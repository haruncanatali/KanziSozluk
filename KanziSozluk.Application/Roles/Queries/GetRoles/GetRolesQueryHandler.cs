using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Roles.Queries.Dtos;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Roles.Queries.GetRoles
{
    public class GetRolesQueryHandler : IRequestHandler<GetRolesQuery, BaseResponseModel<GetRolesVm>>
    {
        private readonly RoleManager<Role> _roleManager;
        private readonly IMapper _mapper;

        public GetRolesQueryHandler(RoleManager<Role> roleManager, IMapper mapper)
        {
            _roleManager = roleManager;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetRolesVm>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
        {
            var query = _roleManager
                .Roles
                .Include(c=>c.UserRoles)
                .ThenInclude(c=>c.User)
                .Where(c => (request.Name == null || c.Name!.ToLower().Contains(request.Name.ToLower())))
                .OrderBy(c=> c.Id)
                .ProjectTo<RoleDto>(_mapper.ConfigurationProvider);

            var (roles, totalSize) = await query.PagingListAsync(request.Page, request.PageSize, cancellationToken);

            return BaseResponseModel<GetRolesVm>.Success(new GetRolesVm{Roles = roles, Page = request.Page, PageSize = request.PageSize, Total = totalSize }, "Roller başarıyla getirildi.");
        }
    }
}
