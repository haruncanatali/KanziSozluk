using FluentValidation;

namespace KanziSozluk.Application.UsersPermissions.Commands.UpdateUserPermissionSp
{
    public class UpdateUserPermissionSpCommandValidator : AbstractValidator<UpdateUserPermissionSpCommand>
    {
        public UpdateUserPermissionSpCommandValidator()
        {
            RuleFor(c => c.UserId)
                .NotNull()
                .WithMessage("Yetkileri düzenlenecek kullanıcı seçilmelidir.");
            RuleFor(c => c.Permissions)
                .NotNull()
                .WithMessage("Düzenlecek kullanıcı yetkileri boş olmamalıdır.")
                .Must(p => p.Count > 0)
                .WithMessage("Düzenlecek kullanıcı yetkileri seçilmelidir.");
        }
    }
}
