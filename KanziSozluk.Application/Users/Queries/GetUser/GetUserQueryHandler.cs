using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Users.Queries.Dtos;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Users.Queries.GetUser
{
    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, BaseResponseModel<GetUserVm>>
    {
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;
        private readonly RoleManager<Role> _roleManager;

        public GetUserQueryHandler(UserManager<User> userManager, IMapper mapper, RoleManager<Role> roleManager)
        {
            _userManager = userManager;
            _mapper = mapper;
            _roleManager = roleManager;
        }

        public async  Task<BaseResponseModel<GetUserVm>> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            var user = await _userManager
                .Users
                .Where(c => c.Id == request.Id)
                .Include(c=>c.UserRoles)
                .ThenInclude(c=>c.Role)
                .ProjectTo<UserDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);

            return BaseResponseModel<GetUserVm>.Success(new GetUserVm{User = user}, "Kullanıcı başarıyla getirildi.");
        }
    }
}
