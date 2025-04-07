using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace KanziSozluk.Application.LoginRecords.Commands.DeleteUserLoginRecordData
{
    public class DeleteUserLoginRecordDataCommandValidator : AbstractValidator<DeleteUserLoginRecordDataCommand>
    {
        public DeleteUserLoginRecordDataCommandValidator()
        {
            RuleFor(c => c.UserId)
                .NotNull()
                .WithMessage("Giriş verileri silinecek kullanıcı seçilmelidir.");
        }
    }
}
