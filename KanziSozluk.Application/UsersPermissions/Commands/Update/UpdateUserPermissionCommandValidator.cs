using FluentValidation;

namespace KanziSozluk.Application.UsersPermissions.Commands.Update
{
    public class UpdateUserPermissionCommandValidator : AbstractValidator<UpdateUserPermissionCommand>
    {
        public UpdateUserPermissionCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotNull()
                .WithMessage("Güncellenecek kullanıcı izni seçilmelidir.");
            RuleFor(c => c.Permission)
                .NotNull()
                .WithMessage("Güncellenecek izin tipini seçiniz.");
            RuleFor(c => c.UserId)
                .NotNull()
                .WithMessage("Güncellencek kullanıcı izni için kullanıcı seçmelisiniz.");
        }
    }
}
