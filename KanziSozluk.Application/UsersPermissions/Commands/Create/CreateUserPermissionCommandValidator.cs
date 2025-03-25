using FluentValidation;

namespace KanziSozluk.Application.UsersPermissions.Commands.Create
{
    public class CreateUserPermissionCommandValidator : AbstractValidator<CreateUserPermissionCommand>
    {
        public CreateUserPermissionCommandValidator()
        {
            RuleFor(c => c.Permission)
                .NotNull()
                .WithMessage("İzin eklemek için izni seçmelisiniz.");
            RuleFor(c => c.UserId)
                .NotNull()
                .WithMessage("İzin eklemek için kulanıcıyı belirtmelisiniz.");
        }
    }
}
