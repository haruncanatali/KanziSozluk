using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace KanziSozluk.Application.Roles.Commands.Update
{
    public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
    {
        public UpdateRoleCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotNull()
                .WithMessage("Güncellenecek rol seçilmelidir.");
            RuleFor(c => c.NewName)
                .NotEmpty()
                .WithMessage("Rol adı girilmelidir.");
        }
    }
}
